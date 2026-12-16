module ContactManager.Domain.Validation

open System
open System.Net.Mail
open ContactManager.Domain

let private maxNameLength = 32
let private maxEmailLength = 254
let private maxEmailLocalPartLength = 64
let private maxEmailDomainLength = 253
let private maxEmailDomainLabelLength = 63

let private trimOrEmpty (value: string) =
    if isNull value then "" else value.Trim()

let private isAsciiLetter (character: char) =
    (character >= 'a' && character <= 'z')
    || (character >= 'A' && character <= 'Z')

let private isAsciiDigit (character: char) =
    character >= '0' && character <= '9'

/// Validates a contact name: Unicode letters, numbers, spaces, periods, and
/// hyphens are allowed, but at least one letter is required so numeric or
/// symbol-only names are rejected.
let validateName (value: string) : Result<string, string> =
    let name = trimOrEmpty value

    if String.IsNullOrWhiteSpace name then
        Error "Name is required."
    elif name.Length > maxNameLength then
        Error $"Name must be no longer than {maxNameLength} characters."
    elif not (name |> Seq.forall (fun character ->
                Char.IsLetterOrDigit character
                || character = ' '
                || character = '.'
                || character = '-')) then
        Error "Name may contain only letters, numbers, spaces, periods, and hyphens."
    elif not (name |> Seq.exists Char.IsLetter) then
        Error "Name must contain at least one letter."
    else
        Ok name

let private isAllowedEmailLocalCharacter (character: char) =
    isAsciiLetter character
    || isAsciiDigit character
    || (match character with
        | '!' | '#' | '$' | '%' | '&' | '\'' | '*' | '+' | '-' | '/' | '='
        | '.' | '?' | '^' | '_' | '`' | '{' | '|' | '}' | '~' -> true
        | _ -> false)

let private isValidEmailLocalPart (localPart: string) =
    localPart.Length > 0
    && localPart.Length <= maxEmailLocalPartLength
    && localPart.[0] <> '.'
    && localPart.[localPart.Length - 1] <> '.'
    && not (localPart.Contains("..", StringComparison.Ordinal))
    && (localPart |> Seq.forall isAllowedEmailLocalCharacter)
    && (localPart |> Seq.exists isAsciiLetter)

let private isAllowedEmailDomainCharacter (character: char) =
    isAsciiLetter character
    || isAsciiDigit character
    || character = '-'
    || character = '.'

let private isValidEmailDomain (domain: string) =
    let labels = domain.Split('.')
    let topLevelLabel = Array.last labels

    domain.Length <= maxEmailDomainLength
    && domain.Contains(".", StringComparison.Ordinal)
    && not (domain.StartsWith(".", StringComparison.Ordinal))
    && not (domain.EndsWith(".", StringComparison.Ordinal))
    && not (domain.Contains("..", StringComparison.Ordinal))
    && (domain |> Seq.forall isAllowedEmailDomainCharacter)
    && (labels
        |> Array.forall (fun label ->
            label.Length > 0
            && label.Length <= maxEmailDomainLabelLength
            && label.[0] <> '-'
            && label.[label.Length - 1] <> '-'))
    // Rejects things like a@1.2: the TLD must be 2+ chars and not all digits.
    && topLevelLabel.Length >= 2
    && not (topLevelLabel |> Seq.forall isAsciiDigit)

let private isFrameworkValidEmail (email: string) =
    // MailAddress provides a final framework parser check. The stricter checks
    // in isValidEmail reject display names and malformed local/domain parts.
    try
        let parsed = MailAddress(email)
        String.Equals(parsed.Address, email, StringComparison.OrdinalIgnoreCase)
    with
    | :? FormatException -> false

let private isValidEmail (email: string) =
    if String.IsNullOrWhiteSpace email || email.Length > maxEmailLength then
        false
    else
        let atIndex = email.IndexOf('@')

        if atIndex <= 0 || atIndex <> email.LastIndexOf('@') || atIndex = email.Length - 1 then
            false
        else
            let localPart = email.Substring(0, atIndex)
            let domain = email.Substring(atIndex + 1).ToLowerInvariant()

            isValidEmailLocalPart localPart
            && isValidEmailDomain domain
            && isFrameworkValidEmail email

let validateEmail (value: string) : Result<string, string> =
    let email = trimOrEmpty value

    if String.IsNullOrWhiteSpace email then
        Error "Email is required."
    elif email.Length > maxEmailLength then
        Error $"Email must be no longer than {maxEmailLength} characters."
    elif not (isValidEmail email) then
        Error "Email must be valid and include at least one letter before @."
    else
        Ok email

let validateContactInput (input: ContactInput) : Result<ContactInput, string> =
    if isNull (box input) then
        Error "Contact input is required."
    else
        let normalized =
            { Name = trimOrEmpty input.Name
              Phone = trimOrEmpty input.Phone
              Email = trimOrEmpty input.Email }

        match validateName normalized.Name with
        | Error message -> Error message
        | Ok name ->
            let phone = normalized.Phone

            if phone.Length < 10
               || phone.Length > 15
               || not (phone |> Seq.forall isAsciiDigit) then
                Error "Phone must contain 10 to 15 digits."
            else
                match validateEmail normalized.Email with
                | Error message -> Error message
                | Ok email ->
                    Ok { normalized with Name = name; Email = email }
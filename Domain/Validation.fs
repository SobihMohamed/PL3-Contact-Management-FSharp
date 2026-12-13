module ContactManager.Domain.Validation

open System
open System.Net.Mail
open ContactManager.Domain

let private maxUsernameLength = 32
let private maxEmailLength = 254
let private maxEmailLocalPartLength = 64

// Keep this list limited to widely used public email providers. Add provider
// domains here when the product decides to support them.
let private supportedPublicEmailDomains =
    set [
        "gmail.com"
        "googlemail.com"
        "yahoo.com"
        "yahoo.co.uk"
        "yahoo.ca"
        "yahoo.com.au"
        "yahoo.co.in"
        "yahoo.co.jp"
        "yahoo.fr"
        "yahoo.de"
        "yahoo.es"
        "yahoo.it"
        "yahoo.com.br"
        "yahoo.com.mx"
        "yahoo.co.id"
        "yahoo.com.sg"
        "outlook.com"
        "outlook.co.uk"
        "outlook.fr"
        "outlook.de"
        "outlook.es"
        "hotmail.com"
        "hotmail.co.uk"
        "hotmail.fr"
        "hotmail.de"
        "hotmail.es"
        "live.com"
        "live.co.uk"
        "msn.com"
        "icloud.com"
        "me.com"
        "mac.com"
        "aol.com"
        "proton.me"
        "protonmail.com"
        "gmx.com"
        "gmx.net"
        "gmx.de"
        "zoho.com"
        "yandex.com"
        "yandex.ru"
        "mail.com"
        "fastmail.com"
        "hey.com"
        "tuta.com"
        "tutanota.com"
    ]

let private trimOrEmpty (value: string) =
    if isNull value then "" else value.Trim()

let private isAsciiLetter (character: char) =
    (character >= 'a' && character <= 'z')
    || (character >= 'A' && character <= 'Z')

let private isAsciiDigit (character: char) =
    character >= '0' && character <= '9'

/// Validates a username: letters, numbers, and underscores are allowed, but
/// at least one letter is required so numeric- or symbol-only names are rejected.
let validateUsername (value: string) : Result<string, string> =
    let username = trimOrEmpty value

    if String.IsNullOrWhiteSpace username then
        Error "Username is required."
    elif username.Length > maxUsernameLength then
        Error $"Username must be no longer than {maxUsernameLength} characters."
    elif not (username |> Seq.forall (fun character -> Char.IsLetterOrDigit character || character = '_')) then
        Error "Username may contain only letters, numbers, and underscores."
    elif not (username |> Seq.exists (fun character -> Char.IsLetter character)) then
        Error "Username must contain at least one letter."
    else
        Ok username

let private isAllowedEmailLocalCharacter (character: char) =
    isAsciiLetter character
    || isAsciiDigit character
    || (match character with
        | '!' | '#' | '$' | '%' | '&' | '\'' | '*' | '+' | '-' | '/' | '='
        | '?' | '^' | '_' | '`' | '{' | '|' | '}' | '~' -> true
        | _ -> false)

let private isValidEmailLocalPart (localPart: string) =
    localPart.Length > 0
    && localPart.Length <= maxEmailLocalPartLength
    && localPart.[0] <> '.'
    && localPart.[localPart.Length - 1] <> '.'
    && not (localPart.Contains("..", StringComparison.Ordinal))
    && (localPart |> Seq.forall isAllowedEmailLocalCharacter)
    && (localPart |> Seq.exists isAsciiLetter)

let private isFrameworkValidEmail (email: string) =
    // MailAddress provides a final framework parser check. The stricter checks
    // in validateEmail reject display names and unsupported provider domains.
    try
        let parsed = MailAddress(email)
        String.Equals(parsed.Address, email, StringComparison.OrdinalIgnoreCase)
    with
    | :? FormatException -> false

let validateEmail (value: string) : Result<string, string> =
    let email = trimOrEmpty value

    if String.IsNullOrWhiteSpace email then
        Error "Email is required."
    elif email.Length > maxEmailLength then
        Error $"Email must be no longer than {maxEmailLength} characters."
    else
        let atIndex = email.IndexOf('@')

        if atIndex <= 0 || atIndex <> email.LastIndexOf('@') || atIndex = email.Length - 1 then
            Error "Email must be a valid address with one @ symbol."
        else
            let localPart = email.Substring(0, atIndex)
            let domain = email.Substring(atIndex + 1).ToLowerInvariant()

            if not (isValidEmailLocalPart localPart) then
                Error "The part before @ must contain at least one letter and use valid email characters."
            elif not (supportedPublicEmailDomains.Contains domain) then
                Error "Use a supported public email provider, such as Gmail, Yahoo, or Outlook."
            elif not (isFrameworkValidEmail email) then
                Error "Email is invalid."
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

        match validateUsername normalized.Name with
        | Error message -> Error message
        | Ok username ->
            let phone = normalized.Phone

            if phone.Length < 10
               || phone.Length > 15
               || not (phone |> Seq.forall isAsciiDigit) then
                Error "Phone must contain 10 to 15 digits."
            else
                match validateEmail normalized.Email with
                | Error message -> Error message
                | Ok email ->
                    Ok { normalized with Name = username; Email = email }

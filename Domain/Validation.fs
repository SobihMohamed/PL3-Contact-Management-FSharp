module ContactManager.Domain.Validation

open ContactManager.Domain
open System.Text.RegularExpressions

let validateContactInput (input: ContactInput) : Result<ContactInput, string> =
    let trimOrEmpty (value: string) = if isNull value then "" else value.Trim()
    let normalized =
        { Name = trimOrEmpty input.Name
          Phone = trimOrEmpty input.Phone
          Email = trimOrEmpty input.Email }
    

    match normalized with
    | { Name = "" } -> Error "Name is required."
    | { Phone = phone } when
        phone.Length < 10
        || phone.Length > 15
        || not (phone |> Seq.forall (fun character -> character >= '0' && character <= '9')) ->
        Error "Phone must contain 10 to 15 digits."
    | { Email = email } when not (Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) ->
        Error "Email is invalid."
    | _ -> Ok normalized

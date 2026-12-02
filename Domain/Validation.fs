module ContactManager.Domain.Validation

open ContactManager.Domain

let validateContactInput (input: ContactInput) : Result<ContactInput, string> =
    // TODO (Task 1 - feature/validation):
    // Trim fields and validate Name, Phone (10-15 digits), and Email using Pattern Matching
    Error "Not implemented yet (Task 1)"
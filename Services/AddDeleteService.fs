module ContactManager.Services.AddDeleteService

open ContactManager.Domain

let addContact (input: ContactInput) (store: ContactStore) : Result<ContactStore, string> =
    // TODO (Task 2 - feature/add-delete-service):
    // Validate input, check duplicate phone, generate next Id, and return Ok (Map.add ...)
    Error "Not implemented yet (Task 2)"

let deleteContact (id: int) (store: ContactStore) : Result<ContactStore, string> =
    // TODO (Task 2 - feature/add-delete-service):
    // Use Map.tryFind + Pattern Matching, then return Ok (Map.remove id store)
    Error "Not implemented yet (Task 2)"
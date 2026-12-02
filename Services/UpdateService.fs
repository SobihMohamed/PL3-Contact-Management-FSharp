module ContactManager.Services.UpdateService

open ContactManager.Domain

let updateContact (id: int) (input: ContactInput) (store: ContactStore) : Result<ContactStore, string> =
    // TODO (Task 3 - feature/update-service):
    // Validate input, find contact, prevent duplicate phone on other IDs, and Copy-and-Update record
    Error "Not implemented yet (Task 3)"
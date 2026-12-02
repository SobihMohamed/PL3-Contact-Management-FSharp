module ContactManager.Infrastructure.JsonStorage

open ContactManager.Domain

let saveContacts (filePath: string) (store: ContactStore) : Result<unit, string> =
    // TODO (Task 5 - feature/json-storage):
    // Serialize Contact list to JSON using System.Text.Json
    Ok ()

let loadContacts (filePath: string) : Result<ContactStore, string> =
    // TODO (Task 5 - feature/json-storage):
    // Load JSON file into ContactStore (return Ok Map.empty if file doesn't exist)
    Ok Map.empty
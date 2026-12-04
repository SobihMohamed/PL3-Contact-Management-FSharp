module ContactManager.Infrastructure.JsonStorage

open System.IO
open System.Text.Json
open ContactManager.Domain

let saveContacts (filePath: string) (store: ContactStore) : Result<unit, string> =
    try
        let contactsList = store |> Map.values |> Seq.toList
        let options = JsonSerializerOptions(WriteIndented = true)
        let json = JsonSerializer.Serialize(contactsList, options)
        File.WriteAllText(filePath, json)
        Ok ()
    with ex ->
        Error (sprintf "Failed to save contacts: %s" ex.Message)

let loadContacts (filePath: string) : Result<ContactStore, string> =
    // TODO (Task 5 - feature/json-storage):
    // Load JSON file into ContactStore (return Ok Map.empty if file doesn't exist)
    Ok Map.empty
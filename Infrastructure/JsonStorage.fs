module ContactManager.Infrastructure.JsonStorage

open System.IO
open System.Text.Json
open ContactManager.Domain

/// Serializes the ContactStore map into a formatted JSON file at the specified path.
let saveContacts (filePath: string) (store: ContactStore) : Result<unit, string> =
    try
        let contactsList = store |> Map.values |> Seq.toList
        let options = JsonSerializerOptions(WriteIndented = true)
        let json = JsonSerializer.Serialize(contactsList, options)
        File.WriteAllText(filePath, json)
        Ok ()
    with ex ->
        Error (sprintf "Failed to save contacts: %s" ex.Message)

/// Loads contacts from a JSON file into a ContactStore map, returning an empty map if the file does not exist.
let loadContacts (filePath: string) : Result<ContactStore, string> =
    try
        if not (File.Exists(filePath)) then
            Ok Map.empty
        else
            let json = File.ReadAllText(filePath)
            if System.String.IsNullOrWhiteSpace(json) then
                Ok Map.empty
            else
                match JsonSerializer.Deserialize<Contact[]>(json) |> Option.ofObj with
                | None -> Ok Map.empty
                | Some contacts ->
                    contacts
                    |> Array.map (fun c -> c.Id, c)
                    |> Map.ofArray
                    |> Ok
    with ex ->
        Error (sprintf "Failed to load contacts: %s" ex.Message)
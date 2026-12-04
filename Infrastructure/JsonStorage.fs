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
    try
        if not (File.Exists(filePath)) then
            Ok Map.empty
        else
            let json = File.ReadAllText(filePath)
            if System.String.IsNullOrWhiteSpace(json) then
                Ok Map.empty
            else
                let contactsList = JsonSerializer.Deserialize<Contact list>(json)
                let store =
                    contactsList
                    |> List.map (fun c -> c.Id, c)
                    |> Map.ofList
                Ok store
    with ex ->
        Error (sprintf "Failed to load contacts: %s" ex.Message)
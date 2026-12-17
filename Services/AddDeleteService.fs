module ContactManager.Services.AddDeleteService

open ContactManager.Domain

let private getNextId (store: ContactStore) : int =
        if Map.isEmpty store then 1
        else (store |> Map.keys |> Seq.max) + 1

let private phoneExists (phone: string) (store: ContactStore) : bool =
    store |> Map.exists (fun _ (c: Contact) -> c.Phone = phone)

let addContact (input: ContactInput) (store: ContactStore) : Result<ContactStore, string> =
    // TODO (Task 2 - feature/add-delete-service):
    // Validate input, check duplicate phone, generate next Id, and return Ok (Map.add ...)
    
    match Validation.validateContactInput input with
    | Error msg -> Error msg
    | Ok valid ->
        if phoneExists valid.Phone store then
            Error "Phone number already exists."
        else
            let newId = getNextId store

            let newContact: Contact =
                { Id = newId
                  Name = valid.Name
                  Phone = valid.Phone
                  Email = valid.Email }

            Ok (Map.add newId newContact store)

let deleteContact (id: int) (store: ContactStore) : Result<ContactStore, string> =
    // TODO (Task 2 - feature/add-delete-service):
    // Use Map.tryFind + Pattern Matching, then return Ok (Map.remove id store)

    match Map.tryFind id store with
    | None -> Error "Contact not found."
    | Some _ -> Ok (Map.remove id store)
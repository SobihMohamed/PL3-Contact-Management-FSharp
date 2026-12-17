module ContactManager.Services.UpdateService

open ContactManager.Domain

let private phoneUsedByAnother (id: int) (phone: string) (store: ContactStore) : bool =
    store
    |> Map.exists (fun key contact -> key <> id && contact.Phone = phone)

let private findContact (id: int) (store: ContactStore) (valid: ContactInput) : Result<Contact * ContactInput, string> =
    match Map.tryFind id store with
    | None -> Error "Contact not found."
    | Some existing -> Ok (existing, valid)

let private ensureUniquePhone (store: ContactStore) (existing: Contact, valid: ContactInput) : Result<Contact * ContactInput, string> =
    if phoneUsedByAnother existing.Id valid.Phone store then
        Error "Phone number already belongs to another contact."
    else
        Ok (existing, valid)

let private applyUpdate (store: ContactStore) (existing: Contact, valid: ContactInput) : ContactStore =
    let updatedContact =
        { existing with
            Name = valid.Name
            Phone = valid.Phone
            Email = valid.Email }

    Map.add existing.Id updatedContact store

let updateContact (id: int) (input: ContactInput) (store: ContactStore) : Result<ContactStore, string> =
    input
    |> Validation.validateContactInput
    |> Result.bind (findContact id store)
    |> Result.bind (ensureUniquePhone store)
    |> Result.map (applyUpdate store)

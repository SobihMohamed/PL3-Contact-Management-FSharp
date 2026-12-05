module ContactManager.Services.SearchService

open ContactManager.Domain
open System
open System.Globalization
open System.Text

// Normalize Arabic and English names
let private normalizeName (value: string) : string =
    value.Trim()
        .Normalize(NormalizationForm.FormD)
        .ToLowerInvariant()
    |> Seq.filter (fun ch ->
        let category = Char.GetUnicodeCategory(ch)
        ch <> '\u0640' &&
        category <> UnicodeCategory.NonSpacingMark &&
        category <> UnicodeCategory.SpacingCombiningMark &&
        category <> UnicodeCategory.EnclosingMark
    )
    |> Seq.map (fun ch ->
        match ch with
        | '\u0622' | '\u0623' | '\u0625' | '\u0671' -> '\u0627'
        | '\u0649' -> '\u064A'
        | '\u0624' -> '\u0648'
        | '\u0626' -> '\u064A'
        | _ -> ch
    )
    |> Array.ofSeq
    |> fun chars -> String(chars).Normalize(NormalizationForm.FormC)


// Normalize phone numbers to English digits
let private normalizePhone (value: string) : string =
    value
    |> Seq.choose (fun ch ->
        if Char.GetUnicodeCategory(ch) = UnicodeCategory.DecimalDigitNumber then
            let digit = Char.GetNumericValue(ch)
            Some(char (int digit + int '0'))
        else
            None
    )
    |> Array.ofSeq
    |> String


// Function 1: General Higher-Order Search
let searchContacts (predicate: Contact -> bool) (store: ContactStore) : Contact list =
    store
    |> Map.filter (fun _ contact -> predicate contact)
    |> Map.values
    |> Seq.toList
    |> List.sortBy (fun c -> normalizeName c.Name)


// Function 2: Search by Name
let searchByName (nameQuery: string) (store: ContactStore) : Contact list =
    if String.IsNullOrWhiteSpace(nameQuery) then
        searchContacts (fun _ -> true) store
    else
        let query = normalizeName nameQuery

        if String.IsNullOrEmpty(query) then
            []
        else
            searchContacts (fun c ->
                normalizeName c.Name |> fun name ->
                    name.Contains(query)
            ) store


// Function 3: Search by Phone
let searchByPhone (phoneQuery: string) (store: ContactStore) : Contact list =
    if String.IsNullOrWhiteSpace(phoneQuery) then
        searchContacts (fun _ -> true) store
    else
        let query = normalizePhone phoneQuery

        if String.IsNullOrEmpty(query) then
            []
        else
            searchContacts (fun c ->
                normalizePhone c.Phone |> fun phone ->
                    phone.Contains(query)
            ) store


// Function 4: Choose the Search Type
let search (searchType: SearchType) (query: string) (store: ContactStore) : Contact list =
    match searchType with
    | ByName -> searchByName query store
    | ByPhone -> searchByPhone query store

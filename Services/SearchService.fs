module ContactManager.Services.SearchService

open ContactManager.Domain

let searchContacts (predicate: Contact -> bool) (store: ContactStore) : Contact list =
    // TODO (Task 4 - feature/search-service):
    // Higher-order function: filter store with Map.filter and sort alphabetically by Name
    []

let searchByName (nameQuery: string) (store: ContactStore) : Contact list =
    // TODO (Task 4 - feature/search-service):
    // Call searchContacts with a case-insensitive partial name predicate
    []

let searchByPhone (phoneQuery: string) (store: ContactStore) : Contact list =
    // TODO (Task 4 - feature/search-service):
    // Call searchContacts with a partial phone predicate
    []

let search (searchType: SearchType) (query: string) (store: ContactStore) : Contact list =
    // TODO (Task 4 - feature/search-service):
    // Use Pattern Matching on SearchType (ByName | ByPhone)
    []
namespace ContactManager.Domain

// Data typed by the user in the Add or Edit form
type ContactInput = {
    Name: string
    Phone: string
    Email: string
}

// A saved contact stored inside our immutable Map
type Contact = {
    Id: int
    Name: string
    Phone: string
    Email: string
}

// Main in-memory database: an immutable F# Map (Key = Id, Value = Contact)
type ContactStore = Map<int, Contact>

// Discriminated Union for choosing how to search
type SearchType =
    | ByName
    | ByPhone
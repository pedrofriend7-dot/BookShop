# Классы книжного магазина

```mermaid
classDiagram
class Book {
 +string Author
 +string Title
 +string Publisher
 +int Year
 +decimal Price
}
class Request {
 +string Customer
 +string Author
 +string Title
}
class Store {
 +List~Book~ Books
 +List~Request~ Waiting
 +List~Request~ Notices
 +Order(Request) bool
 +Receive(Book) List~Request~
}
class Program
Program ..> Store
Store "1" o-- "*" Book
Store "1" o-- "*" Request
```

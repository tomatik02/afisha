# ER-диаграмма (текстовое представление)

```mermaid
erDiagram
  Venue ||--o{ Hall : contains
  Hall ||--o{ Seat : contains
  Hall ||--o{ Session : hosts
  Event ||--o{ Session : scheduled_as
  Session ||--o{ BookingSeat : reserves
  Seat ||--o{ BookingSeat : selected
  Booking ||--o{ BookingSeat : includes
  Venue { int Id PK string Name string Address }
  Hall { int Id PK int VenueId FK string Name int Rows int SeatsPerRow }
  Seat { int Id PK int HallId FK int Row int Number }
  Event { int Id PK string Title string Genre string AgeRating int DurationMinutes }
  Session { int Id PK int EventId FK int HallId FK datetime StartsAt decimal Price }
  Booking { int Id PK string Code UK string CustomerName string Email string Phone bool IsCancelled }
  BookingSeat { int Id PK int BookingId FK int SessionId FK int SeatId FK }
```

Уникальность бронирования обеспечивается уникальным индексом `BookingSeat(SessionId, SeatId)`.

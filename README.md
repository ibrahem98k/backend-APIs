# BookStore API 📚

A comprehensive ASP.NET Core Web API for managing books and authors with advanced features like pagination, sorting, searching, and validation.

## 🚀 Features

- **Full CRUD Operations** for Books and Authors
- **Advanced Pagination** with metadata
- **Dynamic Sorting** (by multiple fields, ascending/descending)
- **Search Functionality** with case-insensitive matching
- **Input Validation** with custom validation attributes
- **Swagger/OpenAPI Documentation**
- **RESTful API Design**
- **.NET 8.0** with modern C# features

## 📋 Endpoints

### Books API (`/books`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/books` | Get all books with pagination and sorting |
| `GET` | `/books/{id}` | Get a single book by ID |
| `POST` | `/books` | Create a new book |
| `PUT` | `/books/{id}` | Update an existing book |
| `DELETE` | `/books/{id}` | Delete a book |
| `GET` | `/books/search` | Search books by title |
| `GET` | `/books/category/{category}` | Get books by category |

### Authors API (`/authors`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/authors` | Get all authors with pagination and sorting |
| `GET` | `/authors/{id}` | Get a single author by ID |
| `POST` | `/authors` | Create a new author |
| `PUT` | `/authors/{id}` | Update an existing author |
| `DELETE` | `/authors/{id}` | Delete an author |
| `GET` | `/authors/search` | Search authors by name |

## 🔧 Query Parameters

### Pagination
- `page` (default: 1) - Page number
- `pageSize` (default: 10) - Items per page

### Sorting
- `sortBy` - Field to sort by (`title`, `category`, `id`, `name`)
- `sortOrder` (default: `asc`) - Sort order (`asc` or `desc`)

### Search
- `query` - Search term for title/name

## 📊 Response Format

### Paginated Response
```json
{
  "data": [...],
  "totalCount": 25,
  "currentPage": 1,
  "pageSize": 10,
  "totalPages": 3,
  "hasPrevious": false,
  "hasNext": true
}
```

### Book Model
```json
{
  "id": 1,
  "title": "Book Title",
  "category": "Novel"
}
```

### Author Model
```json
{
  "id": 1,
  "name": "Author Name"
}
```

## 🛠️ Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/ibrahem98k/backend-APIs.git
   cd backend-APIs/ITS-Backend
   ```

2. **Run the application**
   ```bash
   dotnet run
   ```

3. **Access Swagger UI**
   Navigate to `https://localhost:xxxx/swagger` (check console for actual port)

## 📝 Usage Examples

### Get Books with Pagination and Sorting
```http
GET /books?page=1&pageSize=5&sortBy=title&sortOrder=desc
```

### Search Books
```http
GET /books/search?query=orwell&page=1&pageSize=10
```

### Create a New Book
```http
POST /books
Content-Type: application/json

{
  "title": "1984",
  "category": "Novel"
}
```

### Create a New Author
```http
POST /authors
Content-Type: application/json

{
  "name": "George Orwell"
}
```

## ✅ Validation Rules

### Books
- **Title**: Minimum 3 characters, must be unique
- **Category**: Must be "Novel" or "Documentary"

### Authors
- **Name**: Minimum 3 characters

## 🏗️ Project Structure

```
BookStoreApi/
├── Controllers/
│   ├── BooksController.cs      # Books API endpoints
│   └── AuthorsController.cs   # Authors API endpoints
├── Models/
│   ├── Book.cs                 # Book entity
│   ├── Author.cs               # Author entity
│   ├── BookRequest.cs          # Book creation/update DTO
│   └── AuthorRequest.cs        # Author creation/update DTO
├── Infrastructure/
│   ├── PagedResponse.cs        # Generic pagination wrapper
│   └── AllowedStringsAttribute.cs # Custom validation attribute
├── Program.cs                  # Application configuration
└── BookStoreApi.csproj         # Project file
```

## 🎯 Technical Implementation

### Dynamic Sorting
Uses Expression trees to create dynamic sort expressions:
```csharp
Expression<Func<Book, object>> keySelector = sortBy.ToLower() switch
{
    "title" => b => b.Title,
    "category" => b => b.Category,
    "id" => b => b.Id,
    _ => b => b.Id
};
```

### Custom Validation
```csharp
[AllowedStrings(["Novel", "Documentary"])]
public string Category { get; set; }
```

### Pagination Logic
```csharp
var items = query
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToList();
```

## 🚀 API Features in Detail

### Pagination System
- Automatic total count calculation
- Navigation helpers (`HasPrevious`, `HasNext`)
- Configurable page size

### Search Functionality
- Case-insensitive string matching
- Combined with pagination and sorting
- Available for both books and authors

### Error Handling
- Proper HTTP status codes (400, 404, 201, 204)
- Descriptive error messages
- Validation feedback

## 🔮 Future Enhancements

- [ ] Database integration (Entity Framework Core)
- [ ] Authentication and Authorization
- [ ] Rate limiting
- [ ] Caching
- [ ] Unit tests
- [ ] Docker support
- [ ] API versioning

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📞 Contact

- **GitHub**: [@ibrahem98k](https://github.com/ibrahem98k)
- **Email**: ibrahemkhalilv@gmail.com

---

**Built with ❤️ using ASP.NET Core 8.0**

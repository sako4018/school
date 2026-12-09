# Задача 1: клас Book
class Book:
    def __init__(self, title, author, publication_year, isbn):
        self.title = title
        self.author = author
        self.publication_year = publication_year
        self.isbn = isbn

    def display_info(self):
        print(f"Заглавие: {self.title} | Автор: {self.author} | Година: {self.publication_year} | ISBN: {self.isbn}")

    def is_published_before(self, year):
        if self.publication_year < year:
            return True
        return False


book1 = Book("Под игото", "Иван Вазов", 1894, "978-954-04-0001-1")
book2 = Book("Тютюн", "Димитър Димов", 1951, "978-954-04-0002-8")
book3 = Book("Python Crash Course", "Eric Matthes", 2023, "978-1718502703")

books = [book1, book2, book3]

print("=== Библиотечен каталог ===")
for book in books:
    book.display_info()

print()
print("Книги, издадени преди 2000 г.:")
for book in books:
    if book.is_published_before(2000):
        print(f"- {book.title} ({book.publication_year})")

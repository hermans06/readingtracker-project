# Reading Tracker

My project for Cross Platform Application Development (Year 2).
It is a .NET MAUI app (.NET 10) where you can search for books with the Open Library Search API
and keep your own reading library.

## What it can do

- Search books by title and see the cover, author and year
- Book details page, and adding a book to My Library
- Reading status (Want to Read, Currently Reading, Completed), page progress, rating and review
- Search, filter by status and sort in my library
- Pick my own cover picture for a book (FilePicker), it stays after a restart
- Stats tab with my reading challenge for the year, books per month, average rating and top authors
- Reading history for every book, with a reading streak and pages read in the last 7 days (my extra feature)
- Settings: theme, default sort, yearly goal and cover size (saved with Preferences)
- The library is saved in library.json and the search results are cached in search_cache.json,
  so the last searches still work without internet

## How to run

Open `readingtracker-project.slnx` in Visual Studio and run it on Windows Machine or on an Android emulator.

Book data and covers come from Open Library (https://openlibrary.org).

using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI;

LibraryService libraryService = new LibraryService();
LibraryMenu menu = new LibraryMenu(libraryService);

menu.Run();
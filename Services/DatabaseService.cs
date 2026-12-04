using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using SQLite;
using Contact = Practica9_Agenda_AnderssonBeltre.Models.Contact;

namespace Practica9_Agenda_AnderssonBeltre.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection database;

        public DatabaseService()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "contacts.db3");

            database = new SQLiteAsyncConnection(dbPath);
            database.CreateTableAsync<Contact>().Wait();
        }

        // CREATE / UPDATE
        public async Task<int> SaveContactAsync(Contact contact)
        {
            if (contact.Id != 0)
            {
                return await database.UpdateAsync(contact);
            }
            else
            {
                return await database.InsertAsync(contact);
            }
        }

        // READ
        public async Task<List<Contact>> GetContactsAsync()
        {
            return await database.Table<Contact>().ToListAsync();
        }

        public async Task<Contact> GetContactByIdAsync(int id)
        {
            return await database.Table<Contact>()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }

        // DELETE
        public async Task<int> DeleteContactAsync(Contact contact)
        {
            return await database.DeleteAsync(contact);
        }

        // SEARCH (BONUS)
        public async Task<List<Contact>> SearchContactsAsync(string searchText)
        {
            return await database.Table<Contact>()
                .Where(c => c.Name.Contains(searchText) ||
                            c.Phone.Contains(searchText) ||
                            c.Email.Contains(searchText))
                .ToListAsync();
        }
    }
}
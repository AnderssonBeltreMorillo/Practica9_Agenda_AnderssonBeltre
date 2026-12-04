using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Practica9_Agenda_AnderssonBeltre.Helpers;
using Practica9_Agenda_AnderssonBeltre.Services;
using Contact = Practica9_Agenda_AnderssonBeltre.Models.Contact;

namespace Practica9_Agenda_AnderssonBeltre.ViewModels
{
    public class ContactsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly DatabaseService databaseService;

        public ObservableCollection<Contact> Contacts { get; set; }

        private string name = string.Empty;
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }

        private string phone = string.Empty;
        public string Phone
        {
            get => phone;
            set
            {
                phone = value;
                OnPropertyChanged();
            }
        }

        private string email = string.Empty;
        public string Email
        {
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }

        private string address = string.Empty;
        public string Address
        {
            get => address;
            set
            {
                address = value;
                OnPropertyChanged();
            }
        }

        private string searchText = string.Empty;
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
                _ = SearchContacts();
            }
        }

        private Contact? selectedContact;
        public Contact? SelectedContact
        {
            get => selectedContact;
            set
            {
                selectedContact = value;
                OnPropertyChanged();
                if (value != null)
                {
                    LoadContactForEdit(value);
                }
            }
        }

        public ICommand SaveCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ClearCommand { get; set; }
        public ICommand SelectContactCommand { get; set; }

        private int editingContactId = 0;

        public ContactsViewModel()
        {
            databaseService = new DatabaseService();
            Contacts = new ObservableCollection<Contact>();

            SaveCommand = new RelayCommand(async () => await SaveContact());
            DeleteCommand = new RelayCommand(async () => await DeleteContact());
            ClearCommand = new RelayCommand(ClearForm);
            SelectContactCommand = new Command<Contact>(contact => SelectedContact = contact);

            _ = LoadContacts();
        }

        private Page? ObtenerPaginaActual()
        {
            return Application.Current?.Windows.FirstOrDefault()?.Page;
        }

        private async Task LoadContacts()
        {
            var contacts = await databaseService.GetContactsAsync();
            Contacts.Clear();
            foreach (var contact in contacts)
            {
                Contacts.Add(contact);
            }
        }

        private async Task SearchContacts()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await LoadContacts();
            }
            else
            {
                var results = await databaseService.SearchContactsAsync(SearchText);
                Contacts.Clear();
                foreach (var contact in results)
                {
                    Contacts.Add(contact);
                }
            }
        }

        private async Task SaveContact()
        {
            var pagina = ObtenerPaginaActual();

            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
            {
                if (pagina != null)
                {
                    await pagina.DisplayAlert(
                        "Error",
                        "Nombre y teléfono son obligatorios",
                        "OK");
                }
                return;
            }

            bool esNuevo = editingContactId == 0;

            var contact = new Contact
            {
                Id = editingContactId,
                Name = Name.Trim(),
                Phone = Phone.Trim(),
                Email = Email?.Trim() ?? string.Empty,
                Address = Address?.Trim() ?? string.Empty
            };

            await databaseService.SaveContactAsync(contact);
            await LoadContacts();
            ClearForm();

            if (pagina != null)
            {
                await pagina.DisplayAlert(
                    "Éxito",
                    esNuevo ? "Contacto agregado" : "Contacto actualizado",
                    "OK");
            }
        }

        private async Task DeleteContact()
        {
            var pagina = ObtenerPaginaActual();

            if (SelectedContact == null)
            {
                if (pagina != null)
                {
                    await pagina.DisplayAlert(
                        "Error",
                        "Selecciona un contacto para eliminar",
                        "OK");
                }
                return;
            }

            bool confirm = pagina != null && await pagina.DisplayAlert(
                "Confirmar",
                $"¿Eliminar a {SelectedContact.Name}?",
                "Sí", "No");

            if (confirm)
            {
                await databaseService.DeleteContactAsync(SelectedContact);
                await LoadContacts();
                ClearForm();
            }
        }

        private void LoadContactForEdit(Contact contact)
        {
            editingContactId = contact.Id;
            Name = contact.Name;
            Phone = contact.Phone;
            Email = contact.Email;
            Address = contact.Address;
        }

        private void ClearForm()
        {
            editingContactId = 0;
            Name = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            Address = string.Empty;
            SelectedContact = null;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
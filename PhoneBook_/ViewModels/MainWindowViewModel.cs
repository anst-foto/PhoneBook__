using System;
using System.Collections.ObjectModel;
using System.Reactive;
using MongoDB.Bson;
using MongoDB.Driver;
using PhoneBook_.Models;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace PhoneBook_.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IObservable<bool> _canExecuteClear;
    
    private readonly IMongoCollection<PhoneBookItem> _collection;
    
    
    public ObservableCollection<PhoneBookItem> PhoneBookItems { get; } = [];

    [Reactive] private PhoneBookItem? _selectedItem;

    [Reactive] private ObjectId? _id;
    [Reactive] private string? _lastName;
    [Reactive] private string? _firstName;

    public ObservableCollection<string> Phones { get; } = [];
    
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }
    public ReactiveCommand<Unit, Unit> SaveCommand { get; }

    public MainWindowViewModel()
    {
        var client = new MongoClient("mongodb://root:1234@localhost:27017");
        var db = client.GetDatabase("phonebook");
        _collection = db.GetCollection<PhoneBookItem>("phonebook");

        this.WhenAnyValue(vm => vm.SelectedItem)
            .WhereNotNull()
            .Subscribe(i =>
            {
                Id = i.Id;
                LastName = i.LastName;
                FirstName = i.FirstName;
                
                Phones.Clear();
                foreach (var phone in i.Phones)
                {
                    Phones.Add(phone);
                }
            });

        var canExecuteDelete = this.WhenAnyValue(
            p1 => p1.SelectedItem,
            vm => vm.Id,
            (si, id) => si is not null || 
                        id is not null);

        var canExecuteSave = this.WhenAnyValue(
            vm => vm.LastName,
            vm => vm.FirstName,
            (last, first) => !string.IsNullOrWhiteSpace(last) &&
                             !string.IsNullOrWhiteSpace(first));
        _canExecuteClear = this.WhenAnyValue(
            vm => vm.LastName,
            vm => vm.FirstName,
            (last, first) => !string.IsNullOrWhiteSpace(last) ||
                             !string.IsNullOrWhiteSpace(first));
        
        DeleteCommand = ReactiveCommand.Create(() =>
        {
            var filter = new BsonDocument("_id", Id);
            _collection.DeleteOne(filter);
                
            Clear();
            Load();
        },
            canExecuteDelete);
        SaveCommand = ReactiveCommand.Create(
            () =>
            {
                var document = new PhoneBookItem()
                {
                    LastName = LastName!,
                    FirstName = FirstName!,
                    Phones = [..Phones]
                };
                
                if (Id is null)
                {
                    document.Id = new ObjectId();
                    _collection.InsertOne(document);
                }
                else
                {
                    document.Id = (ObjectId)Id;
                    var filter = new BsonDocument("_id", Id);
                    var result = _collection.ReplaceOne(filter, document);
                }
                
                Clear();
                Load();
            },
            canExecuteSave);
    }

    [ReactiveCommand]
    private void Load()
    {
        var items = _collection.FindSync(new BsonDocument()).ToList();
            
        PhoneBookItems.Clear();
        foreach (var item in items)
        {
            PhoneBookItems.Add(item);
        }
    }

    [ReactiveCommand(CanExecute = nameof(_canExecuteClear))]
    private void Clear()
    {
        SelectedItem = null;

        Id = null;
        LastName = null;
        FirstName = null;
        Phones.Clear();
    }
}
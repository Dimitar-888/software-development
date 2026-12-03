using ToDoManager;

namespace TodoManager_Service_layer
{
    internal class TodoService
    {
        //private readonly List<TodoItem> todos = new List<TodoItem>();
        //private int nextId = 1;

        private readonly ToDoStorage _storage;
        private readonly FileStorage _fileStorage;

        public TodoService(FileStorage file)
        {
            _fileStorage = file;
            this._storage = _fileStorage.Load();
        }


        public IReadOnlyList<TodoItem> GetAll()
        {
            return _storage.ToDos;
        }

        //public void Add(string title, string description, DateTime dueDate)
        //{
        //    TodoItem todoItem = new TodoItem(storage.NextId, title, description, dueDate);
        //    storage.Todos.Add(todoItem);
        //    storage.NextId++;
        //}

        public TodoItem FindById(int id)
        {
            foreach (TodoItem todo in _storage.ToDos)
            {
                if (todo.Id == id)
                {
                    return todo;
                }
            }

            return null;
        }

        public void Add(string title, string description, DateTime dueDate)
        {
            TodoItem todoItem = new TodoItem(_storage.Nextid, title, description, dueDate);
            _storage.ToDos.Add(todoItem);
            _storage.Nextid++;

            _fileStorage.Save(_storage);
        }
        public void Complete(int id)
        {
            TodoItem completedTask = FindById(id);

            if (completedTask == null)
                throw new ArgumentException("Няма задача с такова ID");

            completedTask.Completed();
        }

        public void Delete(int id)
        {
            TodoItem todo = FindById(id);

            if (todo == null)
                throw new ArgumentException("Няма задача с такова ID");
            _storage.ToDos.Remove(todo);
            _fileStorage.Save(_storage);
            

        }
    }
}
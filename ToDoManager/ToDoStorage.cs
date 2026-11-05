using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoManager_Service_layer;

namespace ToDoManager
{
    internal class ToDoStorage
    {
        public int Nextid { get; set; } = 1;

        public List<TodoItem> ToDos { get; set; } = new();
    }
}

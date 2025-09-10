

var todos = new List<string>();
Console.WriteLine("Hello!");
ToDo();


void ToDo()
{
    printQuestions();
    var userInput =  Console.ReadLine();
    if (!isValidInput(userInput))
    {
        do
        {
            Console.WriteLine("Invalid choice.");
            printQuestions();
            userInput = Console.ReadLine();
        } while (!isValidInput(userInput));

        LogicToDo(userInput);
    }
    else
    {
        LogicToDo(userInput);
    }
}

void ShowAllTodos()
{
    // Logic to show all TODOs
    if (todos.Count == 0)
    {
        System.Console.WriteLine("No TODOs have been added yet.");
    }
    else
    {
        foreach (var todo in todos)
        {
            Console.WriteLine($"{todos.IndexOf(todo) + 1}. {todo}");
        }

    }
}

void AddToDo()
{
    System.Console.WriteLine("Enter the TODO description:");
    var todoDescription = Console.ReadLine();
    if (string.IsNullOrEmpty(todoDescription))
    {
        System.Console.WriteLine("The description cannot be empty.");
        AddToDo();
    }
    else if (todos.Any(t => t.Equals(todoDescription, StringComparison.OrdinalIgnoreCase)))
    {
        System.Console.WriteLine("The discription must be unique.");
        AddToDo();
    }
    else
    {
        todos.Add(todoDescription);
        System.Console.WriteLine($"TODO successfully added: {todoDescription}");
    }
}

void RemoveToDo()
{
    System.Console.WriteLine("Select the index of the TODO you want to remove:");
    ShowAllTodos();
    var indexInput = Console.ReadLine();
    if (string.IsNullOrEmpty(indexInput))
    {
        System.Console.WriteLine("Selected index cannot be empty.");
        RemoveToDo();
    }
    else if (!int.TryParse(indexInput, out int index) || index < 1 || index > todos.Count())
    {
        System.Console.WriteLine("The given index is not valiod.");
        RemoveToDo();
    }
    else
    {
        System.Console.WriteLine($"TODO removed: {todos.ElementAt(index - 1)}");
        todos.RemoveAt(index - 1);
    }
}

void LogicToDo(string userInput)
{
    switch (userInput.ToUpper())
    {
        case "S":
            ShowAllTodos();
            ToDo(); // Call ToDo again to allow further actions
            break;
        case "A":
            //Add a TODO
            AddToDo();
            ToDo(); // Call ToDo again to allow further actions
            break;
        case "R":
            //Remove a TODO
            RemoveToDo();
            ToDo(); // Call ToDo again to allow further actions
            break;
        case "E":
            //Exit the program
            Environment.Exit(0);
            break;
    }
}



void printQuestions()
{
    System.Console.WriteLine("What do you want to do?");
    System.Console.WriteLine("[S]ee all TODOs");
    System.Console.WriteLine("[A]dd a TODO");
    System.Console.WriteLine("[R]emove a TODO");
    System.Console.WriteLine("[E]xit");
}

bool isValidInput(string input)
{
    if (input == "S" || input == "s" || input == "A" || input == "a" || input == "R" || input == "r" || input == "E" || input == "e")
    {
        return true;
    }else {
        return false;
    }
}

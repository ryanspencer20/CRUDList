using System;
using System.Reflection.Metadata;
using System.Text;
using System.IO;
/* 
IOT1001 - Programming & Logic
Applied Activity 4
TODO List Manager
*/

// Tasks array for entire program able to get manipulated. 
string [] tasks = new string[10];
// Main Menu Items and Selections.
int DisplayMenu()
{
    Console.WriteLine("\t==WELCOME TO THE TASK MANAGER APPLICATION==\n");
    Console.WriteLine("\t\t==MENU ITEMS==");
    Console.WriteLine("\t\t1. Add a task");
    Console.WriteLine("\t\t2. View all tasks");
    Console.WriteLine("\t\t3. Mark task as complete");
    Console.WriteLine("\t\t4. Delete task");
    Console.WriteLine("\t\t5. View to do list");
    Console.WriteLine("\t\t6. Edit a task");
    Console.WriteLine("\t\t7. Clear all tasks");
    Console.WriteLine("\t\t8. Exit\n");
// Switch Case for user selected Task Manager. 
    Console.Write("Enter the menu item number: ");
    int user = Convert.ToInt32(Console.ReadLine());
    switch (user)
    {
        case 1:
            AddTask();
            AutoSave(); // Auto save called after adding a task to update file.
            break;
        case 2:// Added code to case for multiple use of method viewing tasks to avoid annoying read key redundancy.
            Console.Clear();
            Console.WriteLine("\t==VIEW ALL TASKS==");
            ViewTasks();
            Console.WriteLine("Press any key to continue...\n"); 
            Console.ReadKey();
            break;
        case 3:
            CompletedTask();
            AutoSave(); // Auto save called after completing a task to update file.
            break;
        case 4:
            DeleteTask();
            AutoSave(); // Auto save called after deleting a task to update file.
            break;
        case 5:
            ToDoTasks();
            break;
        case 6:
            EditTasks();
            AutoSave(); // Auto save called after editing a task to update file.
            break;
        case 7:
            ClearTasks();
            AutoSave(); // Auto save called after clearing all tasks to update file.
            break;
        case 8: // Exit case to break main program while loop.
            Console.Clear();
            Console.WriteLine("EXITING PROGRAM...");
            break;
        default: // Invalid input default case. 
            Console.WriteLine("Wrong input! Please try again!");
            break;
    }
    return user; // return integer number of inputed case number for main program while loop to force exit. 
}
// Method for adding a task
void AddTask()
{
    Console.Clear();
    string? input = "";
    do // do while loop for adding task inputed loop if required by user. 
    {
        Console.WriteLine("\t==ADD A TASK==");
        for (int x = 0; x < tasks!.Length; x++)
        {
            if (tasks[x] == null && x < tasks.Length) 
        // Find first empty item in array to meet condition and execute.
            {
                ViewTasks();
                Console.Write("\nEnter the task description: ");
                string? taskDescription = Console.ReadLine();
                tasks[x] = taskDescription!;
                Console.Write("Task added successfully! ");
                Console.WriteLine(tasks[x]); 
                input = "Task Added";   
                break;        
            }
        }
        if (input == "Task Added") // If task was added succesfully, then user input to loop. 
        {        
            Console.Write("\n\nWould you Like to add another task?\nType yes or press enter to continue: ");                      
            input = Console.ReadLine();
            Console.Clear();    
        }
        else // If for loop reached end of loop without an input, display message. 
        {
            Console.Write("Task list is full! Limit reached");
            Loading();
            input = "no";
        }
    } while (input == "yes");   
} 
    

// Method of viewing all the tasks in the array.
void ViewTasks()
{
    int marked = 0;
    int unmarked = 0;
    Console.WriteLine("==CURRENT LIST==");
    for (int i = 0; i < tasks.Length; i++)
    {
        if (tasks[i] != null) // View item if not empty.
        {
            Console.WriteLine($"{i+1}. {tasks[i]}");
            if (tasks[i].Contains(" [Completed]"))
            {
                marked++;
            }
            else
            {
                unmarked++;    
            }
        }
        else if (i == 0 && tasks[0] == null) // If the array is empty, display message. 
        {
            Console.WriteLine("This list is currently empty...");
        }
        else // End of list message once all primary conditions are met.
        { 
            break;
        }
    }
    Console.WriteLine("==END OF LIST==\n");
    Console.WriteLine($"TODO: {unmarked}\nCOMPLETED: {marked}");
}
// Method for selecting tasks for completion.
void CompletedTask()
{
    string? input = "";
    do
    {
        Console.Clear();
        Console.WriteLine("\t==MARK TASK AS COMPLETED==");
        ViewTasks();
        for (int i = 0; i < tasks.Length; i++)
        {   // User input for item number as displayed by ViewTasks Method. 
            Console.Write("\nEnter the task number to mark as complete: ");
            int taskNumber = Convert.ToInt32(Console.ReadLine());
            if (taskNumber > 0 && taskNumber <= tasks!.Length && tasks[taskNumber - 1] != null)
            {   // If String already marked, message will display indicating the mark.
                if (tasks[taskNumber - 1].Contains(" [Completed]"))
                {
                    Console.WriteLine("Already marked as completed!");
                }
                else // Task number minus 1 to correct array position, add the mark to item. 
                {
                    tasks[taskNumber - 1] += " [Completed]";
                    Console.WriteLine(tasks[taskNumber - 1]);
                    Console.WriteLine("==TASK MARKED AS COMPLETED==");
                    input = "Marked";
                    break;
                }
            }
            else //Invalid input, will be redirected to menu. 
            {
                Console.WriteLine("ERROR! Invalid task number!");
            }
        }
        if (input == "Marked") // If marked, ask user to add additional marks. 
        {
            Console.Write("\n\nWould you Like to mark complete on another task?\nType yes or press enter to continue: ");
            input = Console.ReadLine(); // User for method loop if required. 
        }
        else
        {
            input = "no"; // Exit method loop. 
        }
    } while (input == "yes");  
}
// Method for Deleting a task requested by the user.
void DeleteTask()
{
    string? input = "";
    do
    {
        Console.Clear();
        Console.WriteLine("\t==DELETE A TASK==");
        ViewTasks();
        Console.Write("\nEnter the task number to delete: "); // User item input as per ViewTasks Method.
        int taskNumber = Convert.ToInt32(Console.ReadLine());
        if (taskNumber > 0 && taskNumber <= tasks!.Length && tasks[taskNumber - 1] != null)
        { // Execute condition if above input is inbound to succesfull target. 
            // Shift all elements after the deleted item to the left.
            for (int x = taskNumber - 1; x < tasks.Length - 1; x++)
            {
                tasks[x] = tasks[x + 1];
            }
            // Set the last element to null from shifting items to meet required length for array.
            tasks[tasks.Length - 1] = null!;
            Console.WriteLine("==TASK DELETED==");
        }
        else // Invalid input message.
        {
            Console.WriteLine("ERROR! Invalid task number!");
        }
        Console.Write("\n\nWould you Like to delete another task?\nType yes or enter any key: ");
        input = Console.ReadLine();           
    } while (input == "yes");
}
// View Uncompleted Tasks only.
void ToDoTasks()
{
    Console.Clear();
    Console.WriteLine("\t==VIEW TO DO TASKS LIST==");
    int count = 0; // Need counter variable declared and initialized for correct number in the list. 
    string loop = ""; // Needed variable declared and initialized for loop end check for empty list. 
    Console.WriteLine("==CURRENT LIST==");
    for (int i = 0; i < tasks.Length; i++)
    {
        if (tasks[i] != null && i < tasks.Length)
        {
            if (!tasks[i].Contains(" [Completed]")) // Checks for marked completed string. 
            {
                count++; // Add to counter for list number. 
                Console.WriteLine($"{count}. {tasks[i]}");
            }
        }
        else
        {
            loop = "End"; // Replace empty string used as end of loop indicator. 
            break;
        }
    }
    if (loop == "End")
    {
        if (count == 0) // Check with loop end and counter at 0 to indicate empty list. 
        {
            Console.WriteLine("There are no TODO items to display!");
        }
    }
    Console.WriteLine("==END OF LIST==\n");
    Console.WriteLine("Press any key to continue...\n");
    Console.ReadKey();
}
// Method for Editing task descriptions.
void EditTasks()
{
    string? input = "";
    do
    {
        Console.Clear();
        Console.WriteLine("\t==EDIT A TASK==");
        ViewTasks();
        Console.Write("\nEnter the task number to edit: ");
        int taskNumber = Convert.ToInt32(Console.ReadLine()); // User input for number item - 1 w/ ViewTasks method. 
        if (taskNumber > 0 && taskNumber <= tasks!.Length && tasks[taskNumber - 1] != null)
        { // Check for correct position number and user to input new description. 
            Console.Write("Enter the new task description: ");
            tasks[taskNumber - 1] = Console.ReadLine()!;
            Console.WriteLine("==TASK EDITED==");
        }
        else
        {
            Console.WriteLine("ERROR! Invalid task number!"); // Error validation message.
        }
        Console.Write("\n\nWould you Like to edit another task?\nType yes or press enter to continue: ");
        input = Console.ReadLine();            
    } while (input == "yes");
}
// Delete all tasks method. 
void ClearTasks()
{
    Console.Clear();
    Console.WriteLine("\t==CLEAR ALL TASKS==");
    ViewTasks();
    Console.Write("\nAre you sure you want to delete all tasks?\nType yes or press enter to cancel: ");
    string? user = Console.ReadLine(); // User input to ensure this selection is correct. 
    if (user == "yes")
    {
        Array.Clear(tasks, 0, 10); // Deletes array items from position 0 to 9, where 10 is the entire length. 
        Console.Write("Deleting List");
        Loading();
        Console.Clear();
        Console.WriteLine("==TASKS CLEARED==");
        Thread.Sleep(2000); // Sleep for 2 seconds.
    }
    else
    {
        Console.WriteLine("Something Went Wrong!");
        ClearTasks(); // Restart Method for issue with above code or selection. 
    }         
}
// Loading dot animation for slight program delay.
void Loading()
{
    string x = ".";
    for (int i = 0; i < 5; i++) // For loop for dot animation adding to whatever message is displayed before hand. 
    {
        Console.Write(x);
        Thread.Sleep(500);        
    }
}
void AutoLoad()
{
    if(File.Exists("TODO_File.txt")) // Check if file exists before attempting to read. 
    {
        using (StreamReader reader = new StreamReader("TODO_File.txt")) // Using StreamWriter to create or overwrite file.
        {
            for (int i = 0; i < tasks.Length; i++) // Save inventory items in for loop.
            {
                tasks[i] = reader.ReadLine()!; // Read item or "null" if empty.
            }
        }
    }
    else
    {
        File.Create("TODO_File.txt").Close(); // Create file if not found.
    }
}
void AutoSave()
{
    using (StreamWriter writer = new StreamWriter("TODO_File.txt")) // Using StreamWriter to create or overwrite file.
    {
        for (int i = 0; i < tasks.Length; i++) // Save inventory items in for loop.
        {
            if (tasks[i] != null)
            {
                writer.WriteLine(tasks[i]); // Write item or "null" if empty.
            }
            else
            {
                break; // Exit loop if null encountered.
            }
        }
    }
}

void PressEnter()
{
    ConsoleKeyInfo enter;
    Console.Write("\nPress Enter to continue");
    Loading();
    do
    {
        enter = Console.ReadKey(true);
    } while (enter.Key != ConsoleKey.Enter);
}
// Main Program Execution Process for TODO List Manager.
int user = 0;
do
{
    try // Error catching with exception message to loop back to Menu. 
    {
        Console.Clear();
        AutoLoad(); // Auto load method called at start of program to load file if exists.
        user = DisplayMenu(); // Storing returned integer from method to user variable. 
            if (user != 8) // if Switch Case selection not 8: Exit, return to Menu options. 
            {
                Console.Clear();
                Console.Write("Returning to Menu");
                Loading();
                Thread.Sleep(100);
            }
            else // Otherwise, Exit Program by exiting do while loop with message display. 
            {
                Console.Clear();
                Console.Write("Exiting Program");
                PressEnter();
                Loading();
                Console.Clear();
                Console.WriteLine("Have a great day! :)");
                Thread.Sleep(2000);
                
            }
        
    }
    catch (Exception e)
    {
        Console.WriteLine($"An error occurred: {e.Message}"); // Exception message then return to menu. 
        Loading();
    }
} while (user != 8);
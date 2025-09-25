
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.Remoting.Contexts;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace contacts
{
    internal class Programs
    {
        static String filepath = "contact.txt";
        static void Main(string[] args)

        {
            while (true)
            {

                Console.WriteLine("\nwelcome to phonebook");
                Console.WriteLine("press 1 to display contacts");
                Console.WriteLine("press 2 to add  contacts");
                Console.WriteLine("press 3 to edit contacts");
                Console.WriteLine("press 4  to delete contacts");
                Console.WriteLine("press 5 to exit");
                Console.WriteLine("enter your choice");
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Displaycontact();
                        break;
                    case 2:
                        Addcontact();
                        break;
                    case 3:
                        Editcontact();  
                        break;
                    case 4:
                        Deletecontact();
                        break;
                    case 5:
                        return;
                }
            }
        }
        
        public static void Displaycontact()
        {
            if (File.Exists(filepath))
            {
                string[] contacts = File.ReadAllLines(filepath);

                if (contacts.Length == 0)
                {
                    Console.WriteLine("No contacts found.");
                    return;
                }

                foreach (string c in contacts)
                {
                    string[] details = c.Split(',');
                    if (details.Length >= 2)
                    {
                        Console.WriteLine("Name: " + details[0] + "  Number: " + details[1]);
                    }
                }
            }
            else
            {
                Console.WriteLine("No contacts file found.");
            }
        }

        public static void Addcontact()
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            Console.Write("Enter phone number: ");
            string number = Console.ReadLine();

            using (StreamWriter sw = new StreamWriter(filepath, true))
            {
                sw.WriteLine(name + "," + number);
            }

            Console.WriteLine("Contact added successfully.");
        }

        public static void Editcontact()
        {
            if (!File.Exists(filepath))
            {
                Console.WriteLine("No contacts found.");
                return;
            }

            string[] contacts = File.ReadAllLines(filepath);
            Console.Write("Enter name to edit: ");
            string name = Console.ReadLine();

            bool found = false;
            for (int i = 0; i < contacts.Length; i++)
            {
                string[] parts = contacts[i].Split(',');
                if (parts[0] == name)
                {
                    Console.Write("Enter new number: ");
                    parts[1] = Console.ReadLine();
                    contacts[i] = parts[0] + "," + parts[1];
                    found = true;
                }
            }

            if (found)
            {
                File.WriteAllLines(filepath, contacts);
                Console.WriteLine("Contact updated successfully.");
            }
            else
            {
                Console.WriteLine("Contact not found.");
            }
        }

        public static void Deletecontact()
        {
            if (!File.Exists(filepath))
            {
                Console.WriteLine("No contacts found.");
                return;
            }

            string[] contacts = File.ReadAllLines(filepath);
            Console.Write("Enter name to delete: ");
            string name = Console.ReadLine();

            using (StreamWriter sw = new StreamWriter(filepath))
            {
                foreach (string c in contacts)
                {
                    if (!c.StartsWith(name + ","))
                        sw.WriteLine(c);
                }
            }

            Console.WriteLine("Contact deleted successfully.");
        }
    }
}





















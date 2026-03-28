using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Presentation
{

    /// <summary>
    /// Defines methods for displaying and managing user interface operations such as showing menus, handling input, and
    /// performing basic data actions.
    /// </summary>
    /// <remarks>Implementations of this interface provide a contract for user interface components to
    /// interact with users and perform standard operations like adding, deleting, fetching, updating, and listing
    /// items. The specific behavior of each method depends on the implementing class and the context in which it is
    /// used.</remarks>
    public interface IDisplay
    {
        void ShowMenu();
        void Input();
        void Add();
        void Delete();
        void Fetch();
        void Update();
        void ListAll();
    }
}

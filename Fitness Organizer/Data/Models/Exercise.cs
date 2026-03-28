using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Data.Models
{
    [Table("Exercises")]
    public class Exercise
    {
        [Key]
        /// <summary>
        ///Gets or sets the unique identifier for the exercise.
       /// <summary>
        public int Id { get; set; }
        [StringLength(50)]
        [Required]
        /// <summary>
        /// Gets or sets the name of the exercise.
        /// <summary>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the reps of the exercise.
        /// </summary>
        public int Reps { get; set; }
        /// <summary>
        /// Gets or sets the Sets of the execrise.
        /// </summary>
        public int Sets { get; set; }
        /// <summary>
        /// Sets the exercise with planID on workoutPlan.
        /// </summary>
        public int PlanId { get; set; }
        public  WorkoutPlan WorkoutPlan { get; set; }


    }
}




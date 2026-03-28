using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Organizer.Data.Models
{
/// <summary>
/// Represents a workout plan that defines a set of exercises, their difficulty, and identifying information.
/// </summary>
    public class WorkoutPlan
    {
        /// <summary>
        /// Gets or sets the unique identifier for the workout plan.
        /// </summary>
        [Key]
        public int Id { get; set; }
        [Column(TypeName = "VarChar(100)")]
        [Required]
          ///<summary>
          ///Gets or sets the name of the workout plan.
          ///</summary>      
        public string Name { get; set; } =string.Empty;
        [MaxLength(500)]
        ///<summary>
        //Gets or sets the difficulty level (Beginner, Advanced or Intermediate) of the workout plan.
        ///</summary>  
        public string Difficulty { get; set; } = string.Empty;
        [Column("difficulty")]
        
        public List<Exercise> Exercises { get; set; } 
        

    }
}

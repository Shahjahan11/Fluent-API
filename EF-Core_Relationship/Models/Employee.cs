using System.ComponentModel.DataAnnotations;

namespace EF_Core_Relationships.Models
{
    public class Employee
    {
        
        public int EmployeeId { get; set; } //Primary key
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long Salary { get; set; }

        //One-to-one relationship with EmployeeDetails
        public EmployeeDetails EmployeeDetails {get;set;} //Reference navigation to dependent

        //One-to-many relationship with Manager

        public int ManagerId {get;set;} ///Foreign key property
        
        public Manager Manager {get;set;} /// Navigation propery to represent the manager
        
        //Many to many relationship

        public ICollection<EmployeeProject> EmployeeProjects {get;set;} ///Collection Navigation propery

    }
}
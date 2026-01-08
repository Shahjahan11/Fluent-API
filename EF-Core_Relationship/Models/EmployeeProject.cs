namespace EF_Core_Relationships.Models
{
    //junctions table entity

    public class EmployeeProject
    {
        public int EmployeeId {get;set;}

        public Employee Employee {get;set;} ///Reference Navigation propery
        public int ProjectId {get;set;}
        public Project Project {get;set;} //Reference navigation property

    }
    
}
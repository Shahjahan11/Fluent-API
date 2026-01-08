/// Fluent API

1. A fluent api is an application programming interface
2. It's designed to provide a more expressive and readable way of configuring an api.
3. it is implemented by using method chaining.

[Note]

Fluent API is not limited to the EF core.

In addition to EF Core,Other framworks and libraries also use fluent api's for configarations..

Other frameworks using FluentApi
1.AutoMapper
2.Asp.net core
3.Asp.net WebApi
4.FluentValidation



To understand Fluent api,we have to understand Method Chaining...

[Method Chaining]

It’s programming technique that involves invoking multiple methods on an object calls single statement by chaining the method calls together.

It’s Commonly used in various programming language and frameworks including libraries and APIs.



EF core and Fluent Api
1.Creating and configuring model 
2.Configuring types
3.Keys
4.Indexes 
5.Relationship

[Note]
You can also use Data Annotations to configure model.




**One-to-One relationship ??

=> 
In the context of EF core:
 
If one entity is associated with at most one other entity we call it as one-to-one relationship.

In the context of relational database:

If each row in one table has only one related row in another table,we call it as one-to-one relationship.

In SQL Server one-to-one relationship can be created using :
   -Primary Key
   -Unique foreign key

In one-to-one relationship

Principal entity           Dependent entity
     |                            |
   Primary key                Foreign key  
       Reference Navigation property



///One-to-many relationship

=> One-to-many relationship is used when a single entity is associated with any number of other entities.

In the context of relational database:

If each row from one table has multiple matching rows in another table,we call it as one-to-many relationship.

In SQL Server One-to-Many relationship can be created using:
    -Primary key
    -Foreign key



   Principal entity    Dependent entity
        |                    |
      Primary key          Foreign key
    Reference Navigation property and Collection navigation propery    



///Many-to-Many relationship

=> Server Many to many relationship is used when one entity type is associated with any number of entities of the same or another entity type.

In the context of relational database:
Row from one table can have multiple matching rows in another table and vice versa.


In SQL Server many-to-many relationship can be created using junction table/bridging table,which connects other two tables..

This table will contain primary key columns of other two tables.




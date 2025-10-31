using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoData.Models
{
    public class Person
    {
         public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]  
        public string? Email { get; set; }
    }
}


//----------------------------------------------------->NOTE: The code you write in the databse first in the ssms then run the application after successfull connection 
//--create database DapperDemo
//--use database DapperDemo
//--go

//--create table Person
//--(
//-- Id int primary key identity,
//-- Name nvarchar(30) not null,
//-- Email nvarchar(50) not null
//--)
//--go

//--insert into Person (Name, Email)
//--values ('John','john@rediff.com'), ('Ravindra', 'ravindra@xyz.com')
//--go




using Data;
using Models;
using System;
using System.ComponentModel;
using System.Data;

namespace Service
{
    public class PersonService
    {
        private readonly IHandler _handler;
        public PersonService(IHandler handler)
        {
             _handler = handler;   
        }

        public async Task Get(string Id)
        {
            try
            {
              var getPerson =  _handler.GetPerson(Id);

            }
            catch 
            { 
            }
        }
        public async Task Update(Person person)
        {
            try
            {
                var getPerson = _handler.UpdatePerson(person);

            }
            catch
            {
            }
        }
        public async Task Create(Person person)
        {
            try
            {
                var getPerson = _handler.AddPerson(person);

            }
            catch
            {
            }
        }
        public async Task Delete(Person person)
        {
            try
            {
                //Logic
                var getPerson = _handler.DeletePerson(person);

            }
            catch
            {
            }
        }
    }
}

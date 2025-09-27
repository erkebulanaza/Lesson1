using Dapper;
using HW59.Models;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace HW59.Services;

public class GadgetServices
{
    private readonly NpgsqlConnection _connection;
    public GadgetServices(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public List<Gadget> GetAll()
    { 
        var selectQuery = $@"SELECT
                                   id as {nameof(Gadget.Id)},
                                   name as {nameof(Gadget.Name)},
                                   description as {nameof(Gadget.Description)}
                                   FROM gadgets;";
        return _connection.Query<Gadget>(selectQuery).ToList();
    }
 
    public Gadget GetById(int id)
    {
        var selectQuery = $@"SELECT
                                    id as {nameof(Gadget.Id)},
                                    name as {nameof(Gadget.Name)},
                                    description as {nameof(Gadget.Description)}
                                    FROM gadgets Where id = @id";
        return _connection.Query<Gadget>(selectQuery, new { Id = id }).FirstOrDefault();    
    }

    public List<Gadget> GetByName(string name)
    {
        var selectQuery = $@"SELECT
                                    id as {nameof(Gadget.Id)},
                                    name as {nameof(Gadget.Name)},
                                    description as {nameof(Gadget.Description)}
                                    FROM gadgets Where name = @name";
        return _connection.Query<Gadget>(selectQuery, new { Name = name }).ToList();  
    }

    public int Add([FromQuery]Gadget gadget)
    {
        var insertQuery = $@"INSERT into gadgets 
                                    (name, description) 
                                    values (@{nameof(Gadget.Name)}, @{nameof(Gadget.Description)})";
        return _connection.Query<int>(insertQuery, gadget).FirstOrDefault();
    }

    public bool Delete(int id)
    {
        var deleteQuery = $@"DELETE from gadgets
        WHERE id = @id";
        _connection.Execute(deleteQuery, new {id = id});
        return true;
    }
    
    public bool Update(int id, string name, string description)
    {
        var updateQuery = $@"UPDATE gadgets
                                            SET name = @name,
                                            description = @description
                                            WHERE id = @id";
        var rowsAffected = _connection.Execute(updateQuery, new { id, name, description });
        return rowsAffected > 0;
    }

}
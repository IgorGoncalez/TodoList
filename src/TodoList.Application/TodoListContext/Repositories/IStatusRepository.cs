using IT.Core.Data.Domain.Repositories;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Application.TodoListContext.Repositories;

public interface IStatusRepository : IRepository<Status> { }

using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public bool IsDeleted { get; set; }
}

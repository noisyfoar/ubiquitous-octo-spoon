using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FileAdminPanel.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Без хэша, как требовалось
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Один пользователь может иметь несколько сборок
        public virtual ICollection<Build> Builds { get; set; } = new List<Build>();
    }

    public class Build
    {
        [Key]
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        public string VersionTag { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsPublished { get; set; } = false;

        // Внешний ключ на пользователя
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        // Связь многие-ко-многим с модулями
        public virtual ICollection<BuildModule> BuildModules { get; set; } = new List<BuildModule>();
    }

    public class BuildModule
    {
        [Key]
        public int Id { get; set; }

        public int BuildId { get; set; }
        public virtual Build Build { get; set; } = null!;

        public int ModuleId { get; set; }
        public virtual Module Module { get; set; } = null!;
    }

    public class Module
    {
        [Key]
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public virtual ICollection<BuildModule> BuildModules { get; set; } = new List<BuildModule>();
        public virtual ICollection<DistributableFile> Files { get; set; } = new List<DistributableFile>();
    }

    public class DistributableFile
    {
        [Key]
        public int Id { get; set; }

        public string updateTo { get; set; } = string.Empty;      
        public string localPath { get; set; } = string.Empty;     
        public long lastModified { get; set; }    
        public long fileSize { get; set; }        
        public string version { get; set; } = string.Empty;       

        public int ModuleId { get; set; }
        public virtual Module Module { get; set; } = null!;

        public virtual ICollection<Condition> Conditions { get; set; } = new List<Condition>();
    }

    public class Condition
    {
        [Key]
        public int Id { get; set; }

        public int DistributableFileId { get; set; }
        public virtual DistributableFile File { get; set; } = null!;

        public string type { get; set; } = "or-not"; 
        public string checksumType { get; set; } = "sha256";
        public string checksum { get; set; } = string.Empty;
        public string conditionName { get; set; } = string.Empty;
    }
}

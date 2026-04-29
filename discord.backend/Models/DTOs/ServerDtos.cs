using System.ComponentModel.DataAnnotations;

namespace Discord.Models.DTOs;

/// <summary>
/// Représentation publique d'un serveur
/// </summary>
public class ServerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int OwnerId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Payload pour la création d'un serveur.
/// Pour l'instant seul le nom est pris en compte.
/// </summary>
public class CreateServerDto
{
    [Required(ErrorMessage = "Le nom du serveur est requis")]
    [MinLength(3, ErrorMessage = "Le nom du serveur doit contenir au moins 3 caractères")]
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Payload pour la mise à jour d'un serveur.
/// Pour l'instant seul le nom est pris en compte.
/// </summary>
public class UpdateServerDto
{
    [Required(ErrorMessage = "Le nom du serveur est requis")]
    [MinLength(3, ErrorMessage = "Le nom du serveur doit contenir au moins 3 caractères")]
    public string Name { get; set; } = string.Empty;
}

public class ServerCategoryDto
{
    public int Id { get; set; }
    public int ServerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateServerCategoryDto
{
    [Required(ErrorMessage = "Le nom de la catégorie est requis")]
    [MinLength(3, ErrorMessage = "Le nom de la catégorie doit contenir au moins 3 caractères")]
    public string Name { get; set; } = string.Empty;
}

public class UpdateServerCategoryDto
{
    [Required(ErrorMessage = "Le nom de la catégorie est requis")]
    [MinLength(3, ErrorMessage = "Le nom de la catégorie doit contenir au moins 3 caractères")]
    public string Name { get; set; } = string.Empty;
}

public class ChannelDto
{
    public int Id { get; set; }
    public int ServerId { get; set; }
    public int? CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateChannelDto
{
    [Required(ErrorMessage = "Le nom du channel est requis")]
    [MinLength(3, ErrorMessage = "Le nom du channel doit contenir au moins 3 caractères")]
    public string Name { get; set; } = string.Empty;

    public int? CategoryId { get; set; }
}

public class UpdateChannelDto
{
    [Required(ErrorMessage = "Le nom du channel est requis")]
    [MinLength(3, ErrorMessage = "Le nom du channel doit contenir au moins 3 caractères")]
    public string Name { get; set; } = string.Empty;

    public int? CategoryId { get; set; }
}

public class ChatDto
{
    public int Id { get; set; }
    public int ChannelId { get; set; }
    public int SenderId { get; set; }
    public string SenderUsername { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool HasBeenEdited { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateChatDto
{
    [Required(ErrorMessage = "Le contenu du message est requis")]
    [MinLength(1, ErrorMessage = "Le message ne peut pas être vide")]
    public string Content { get; set; } = string.Empty;
}

public class UpdateChatDto
{
    [Required(ErrorMessage = "Le contenu du message est requis")]
    [MinLength(1, ErrorMessage = "Le message ne peut pas être vide")]
    public string Content { get; set; } = string.Empty;
}
using Xunit;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NotesApp.Application.Services;
using NotesApp.Application.DTOs;
using NotesApp.Domain.Interfaces;
using NotesApp.Domain.Entities;

namespace NotesApp.Tests;

public class NoteServiceTests
{
    [Fact]
    public async Task Should_Return_All_Notes()
    {
        var repo = new Mock<INoteRepository>();
        repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Note>
        {
            new Note { Id = 1, Text = "Test" }
        });

        var service = new NoteService(repo.Object);
        var result = await service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Test", result.First().Text);
    }

    [Fact]
    public async Task Should_Add_Note()
    {
        var repo = new Mock<INoteRepository>();
        var service = new NoteService(repo.Object);

        await service.AddAsync(new NoteDto { Text = "New note" });

        repo.Verify(r => r.AddAsync(It.Is<Note>(n => n.Text == "New note")), Times.Once);
    }

    [Fact]
    public async Task Should_Update_Note_When_Exists()
    {
        var existing = new Note { Id = 5, Text = "Old" };
        var repo = new Mock<INoteRepository>();
        repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(existing);
        var service = new NoteService(repo.Object);

        await service.UpdateAsync(new NoteDto { Id = 5, Text = "Updated" });

        repo.Verify(r => r.UpdateAsync(It.Is<Note>(n => n.Id == 5 && n.Text == "Updated")), Times.Once);
    }

    [Fact]
    public async Task Should_Not_Update_When_Note_Not_Found()
    {
        var repo = new Mock<INoteRepository>();
        repo.Setup(r => r.GetByIdAsync(9)).ReturnsAsync((Note?)null);
        var service = new NoteService(repo.Object);

        await service.UpdateAsync(new NoteDto { Id = 9, Text = "X" });

        repo.Verify(r => r.UpdateAsync(It.IsAny<Note>()), Times.Never);
    }

    [Fact]
    public async Task Should_Delete_Note_By_Id()
    {
        var repo = new Mock<INoteRepository>();
        var service = new NoteService(repo.Object);

        await service.DeleteAsync(3);

        repo.Verify(r => r.DeleteAsync(3), Times.Once);
    }
}



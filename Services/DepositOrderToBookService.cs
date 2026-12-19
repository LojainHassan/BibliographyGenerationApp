using AutoMapper;
using BibliographyGenerationApp.Contracts;
using BibliographyGenerationApp.Data;
using BibliographyGenerationApp.DTOs;
using BibliographyGenerationApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliographyGenerationApp.Services;

public class DepositOrderToBookService : IDepositOrderBookService
{
    private readonly BibliographyDbContext _db;
    private readonly IMapper _mapper;

    public DepositOrderToBookService(
        BibliographyDbContext db,
        IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<List<DepositOrderBookDto>> GetByDepositOrderIdAsync(Guid depositOrderId)
    {
        var allBooks = await _db.DepositOrderToBooks
            .Where(x => x.DepositOrderId == depositOrderId)
            .ToListAsync();

        var allBooksDto = _mapper.Map<List<DepositOrderBookDto>>(allBooks);

        return allBooksDto;
    }

    public async Task<DepositOrderBookDto?> GetByIdAsync(Guid id)
    {
        var book = await _db.DepositOrderToBooks
            .FirstOrDefaultAsync(x => x.Id == id);

        if (book is null)
        {
            return null;
        }

        var bookDto = _mapper.Map<DepositOrderBookDto>(book);

        return bookDto;
    }

    public async Task<DepositOrderBookDto> CreateAsync(CreateUpdateBookDto line)
    {
        var book = _mapper.Map<DepositOrderBook>(line);

        _db.DepositOrderToBooks.Add(book);

        await _db.SaveChangesAsync();

        var bookDto = _mapper.Map<DepositOrderBookDto>(book);

        return bookDto;
    }

    public async Task<bool> UpdateAsync(DepositOrderBookDto line)
    {
        var existing = await _db.DepositOrderToBooks
            .FirstOrDefaultAsync(x => x.Id == line.Id);

        if (existing is null)
        {
            return false;
        }

        _mapper.Map(line, existing);

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _db.DepositOrderToBooks
            .FirstOrDefaultAsync(x => x.Id == id);

        if (existing is null)
        {
            return false;
        }

        _db.DepositOrderToBooks.Remove(existing);

        await _db.SaveChangesAsync();

        return true;
    }
}

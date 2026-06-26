using GuessTheCountries.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuessTheCountries.Services;

public interface IResultStorage
{
    List<GameResult> Load();
    void Save(List<GameResult> results);
}

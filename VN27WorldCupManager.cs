using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class VN27WorldCupTeam
{
    public string teamName;
    public int played, wins, draws, losses, goalsFor, goalsAgainst, points;
    public int GoalDifference { get { return goalsFor - goalsAgainst; } }

    public void AddResult(int scored, int conceded)
    {
        played++;
        goalsFor += scored;
        goalsAgainst += conceded;
        if (scored > conceded) { wins++; points += 3; }
        else if (scored == conceded) { draws++; points += 1; }
        else losses++;
    }
}

[Serializable]
public class VN27WorldCupMatch
{
    public VN27WorldCupTeam home;
    public VN27WorldCupTeam away;
    public int matchday;
    public bool played;
    public int homeGoals;
    public int awayGoals;
}

[Serializable]
public class VN27WorldCupGroup
{
    public string groupName;
    public List<VN27WorldCupTeam> teams = new List<VN27WorldCupTeam>();
    public List<VN27WorldCupMatch> matches = new List<VN27WorldCupMatch>();
}

public class VN27WorldCupManager : MonoBehaviour
{
    [Header("Copa do Mundo VN 27 - formato de 48 seleções")]
    [Tooltip("Cadastre exatamente 48 seleções. Os nomes são exemplos editáveis.")]
    public List<string> nationalTeams = new List<string>()
    {
        "Brasil", "Argentina", "Uruguai", "Colômbia",
        "Chile", "Equador", "Paraguai", "Peru",
        "Estados Unidos", "México", "Canadá", "Costa Rica",
        "Inglaterra", "França", "Alemanha", "Espanha",
        "Portugal", "Países Baixos", "Bélgica", "Croácia",
        "Itália", "Dinamarca", "Suíça", "Áustria",
        "Marrocos", "Senegal", "Nigéria", "Egito",
        "Gana", "Costa do Marfim", "Camarões", "Argélia",
        "Japão", "Coreia do Sul", "Austrália", "Irã",
        "Arábia Saudita", "Catar", "Iraque", "Uzbequistão",
        "Nova Zelândia", "Fiji", "Jamaica", "Panamá",
        "Honduras", "El Salvador", "Ucrânia", "Suécia"
    };

    [HideInInspector] public List<VN27WorldCupGroup> groups = new List<VN27WorldCupGroup>();
    [HideInInspector] public List<VN27WorldCupTeam> qualifiedTeams = new List<VN27WorldCupTeam>();

    public void GenerateTournament()
    {
        if (nationalTeams == null || nationalTeams.Count != 48)
        {
            Debug.LogError("A Copa do Mundo VN 27 precisa de exatamente 48 seleções.");
            return;
        }

        groups.Clear();
        qualifiedTeams.Clear();

        List<string> shuffled = new List<string>(nationalTeams);
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            string temp = shuffled[i];
            shuffled[i] = shuffled[j];
            shuffled[j] = temp;
        }

        for (int g = 0; g < 12; g++)
        {
            VN27WorldCupGroup group = new VN27WorldCupGroup();
            group.groupName = "Grupo " + (char)('A' + g);

            for (int t = 0; t < 4; t++)
                group.teams.Add(new VN27WorldCupTeam { teamName = shuffled[g * 4 + t] });

            CreateGroupFixtures(group);
            groups.Add(group);
        }

        Debug.Log("Copa do Mundo VN 27 criada: 12 grupos, 48 seleções.");
    }

    private void CreateGroupFixtures(VN27WorldCupGroup group)
    {
        // Todos contra todos em turno único: 3 rodadas, 6 jogos por grupo.
        int[,] rounds = new int[,]
        {
            { 0, 1, 2, 3 },
            { 0, 2, 1, 3 },
            { 0, 3, 1, 2 }
        };

        for (int r = 0; r < 3; r++)
        {
            group.matches.Add(new VN27WorldCupMatch {
                home = group.teams[rounds[r, 0]],
                away = group.teams[rounds[r, 1]],
                matchday = r + 1
            });
            group.matches.Add(new VN27WorldCupMatch {
                home = group.teams[rounds[r, 2]],
                away = group.teams[rounds[r, 3]],
                matchday = r + 1
            });
        }
    }

    public bool RecordGroupResult(string groupName, int matchIndex, int homeGoals, int awayGoals)
    {
        VN27WorldCupGroup group = groups.FirstOrDefault(g => g.groupName == groupName);
        if (group == null || matchIndex < 0 || matchIndex >= group.matches.Count)
            return false;

        VN27WorldCupMatch match = group.matches[matchIndex];
        if (match.played || homeGoals < 0 || awayGoals < 0)
            return false;

        match.homeGoals = homeGoals;
        match.awayGoals = awayGoals;
        match.played = true;
        match.home.AddResult(homeGoals, awayGoals);
        match.away.AddResult(awayGoals, homeGoals);
        return true;
    }

    public List<VN27WorldCupTeam> GetGroupTable(string groupName)
    {
        VN27WorldCupGroup group = groups.FirstOrDefault(g => g.groupName == groupName);
        if (group == null) return new List<VN27WorldCupTeam>();

        return group.teams
            .OrderByDescending(t => t.points)
            .ThenByDescending(t => t.GoalDifference)
            .ThenByDescending(t => t.goalsFor)
            .ThenBy(t => t.teamName)
            .ToList();
    }

    public bool QualifyForRoundOf32()
    {
        if (groups.Count != 12 || groups.Any(g => g.matches.Any(m => !m.played)))
        {
            Debug.LogWarning("Finalize os 72 jogos da fase de grupos antes de classificar.");
            return false;
        }

        List<VN27WorldCupTeam> thirdPlaced = new List<VN27WorldCupTeam>();
        qualifiedTeams.Clear();

        foreach (VN27WorldCupGroup group in groups)
        {
            List<VN27WorldCupTeam> table = GetGroupTable(group.groupName);
            qualifiedTeams.Add(table[0]);
            qualifiedTeams.Add(table[1]);
            thirdPlaced.Add(table[2]);
        }

        qualifiedTeams.AddRange(thirdPlaced
            .OrderByDescending(t => t.points)
            .ThenByDescending(t => t.GoalDifference)
            .ThenByDescending(t => t.goalsFor)
            .Take(8));

        Debug.Log("Classificados para as oitavas de final? Não: para a fase de 32: " +
                  qualifiedTeams.Count + " seleções.");
        return qualifiedTeams.Count == 32;
    }
}

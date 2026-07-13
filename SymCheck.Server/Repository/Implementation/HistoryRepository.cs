using Google.Cloud.Firestore;
using SymCheck.Server.Domain.DTOs;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;

namespace SymCheck.Server.Repository.Implementation
{
    public class HistoryRepository : IHistoryRepository
    {
        private readonly FirestoreDb _firestoreDb;

        public HistoryRepository(FirestoreDb firestoreDb)
        {
            _firestoreDb = firestoreDb;
        }

        public async Task AddHistoryAsync(string userId, HistoryEntryDTO entry)
        {
            var docRef = _firestoreDb
                .Collection("history")
                .Document(userId);

            var snapshot = await docRef.GetSnapshotAsync();

            // IMPORTANT: lucrăm cu Dictionary, nu DTO
            List<Dictionary<string, object>> currentHistory = new();

            if (snapshot.Exists && snapshot.ContainsField("entries"))
            {
                currentHistory = snapshot.GetValue<List<Dictionary<string, object>>>("entries")
                                 ?? new List<Dictionary<string, object>>();
            }

            var newEntry = new Dictionary<string, object>
            {
                ["symptoms"] = entry.Symptoms ?? new List<string>(),
                ["timestamp"] = entry.Timestamp,
                ["predictions"] = entry.Predictions == null
                    ? new List<Dictionary<string, object>>()
                    : entry.Predictions.Select(p => new Dictionary<string, object>
                    {
                        ["disease"] = p.Disease ?? "",
                        ["confidence"] = p.Confidence,
                        ["explanation"] = new Dictionary<string, object>
                        {
                            ["matchedSymptoms"] = p.Explanation?.MatchedSymptoms ?? new List<string>(),
                            ["missingSymptoms"] = p.Explanation?.MissingSymptoms ?? new List<string>()
                        }
                    }).ToList()
            };

            currentHistory.Add(newEntry);

            await docRef.SetAsync(new
            {
                entries = currentHistory
            });
        }

        public async Task<List<HistoryEntryDTO>> GetHistoryAsync(string userId)
        {
            var doc = await _firestoreDb
                .Collection("history")
                .Document(userId)
                .GetSnapshotAsync();

            if (!doc.Exists)
                return new List<HistoryEntryDTO>();

            if (!doc.TryGetValue<object>("entries", out var data))
                return new List<HistoryEntryDTO>();

            var result = new List<HistoryEntryDTO>();

            if (data is IEnumerable<object> entries)
            {
                foreach (var entryObj in entries)
                {
                    if (entryObj is Dictionary<string, object> entryDict)
                    {
                        var entry = new HistoryEntryDTO();

                        // ================= SYMPTOMS =================

                        if (entryDict.TryGetValue("symptoms", out var symptomsObj)
                            && symptomsObj is IEnumerable<object> symptoms)
                        {
                            entry.Symptoms = symptoms
                                .Select(s => s.ToString())
                                .ToList();
                        }

                        // ================= PREDICTIONS =================

                        if (entryDict.TryGetValue("predictions", out var predictionsObj)
                            && predictionsObj is IEnumerable<object> predictions)
                        {
                            var preds = new List<DiseasePredictionDTO>();

                            foreach (var p in predictions)
                            {
                                if (p is Dictionary<string, object> pDict)
                                {
                                    var pred = new DiseasePredictionDTO();

                                    if (pDict.TryGetValue("disease", out var disease))
                                        pred.Disease = disease?.ToString();

                                    if (pDict.TryGetValue("confidence", out var conf))
                                        pred.Confidence = Convert.ToDouble(conf);

                                    // ================= EXPLANATION =================

                                    if (pDict.TryGetValue("explanation", out var expObj)
                                        && expObj is Dictionary<string, object> expDict)
                                    {
                                        var explanation = new ExplanationDTO();

                                        if (expDict.TryGetValue("matchedSymptoms", out var matchedObj)
                                            && matchedObj is IEnumerable<object> matchedList)
                                        {
                                            explanation.MatchedSymptoms =
                                                matchedList
                                                .Select(x => x.ToString())
                                                .ToList();
                                        }

                                        if (expDict.TryGetValue("missingSymptoms", out var missingObj)
                                            && missingObj is IEnumerable<object> missingList)
                                        {
                                            explanation.MissingSymptoms =
                                                missingList
                                                .Select(x => x.ToString())
                                                .ToList();
                                        }

                                        pred.Explanation = explanation;
                                    }

                                    preds.Add(pred);
                                }
                            }

                            entry.Predictions = preds;
                        }

                        // ================= TIMESTAMP =================

                        if (entryDict.TryGetValue("timestamp", out var timestampObj))
                        {
                            if (timestampObj is Timestamp ts)
                                entry.Timestamp = ts.ToDateTime();

                            else if (timestampObj is DateTime dt)
                                entry.Timestamp = dt;

                            else if (timestampObj is string s
                                && DateTime.TryParse(s, out var parsed))
                            {
                                entry.Timestamp = parsed;
                            }
                        }

                        result.Add(entry);
                    }
                }
            }

            return result;
        }
    }
}

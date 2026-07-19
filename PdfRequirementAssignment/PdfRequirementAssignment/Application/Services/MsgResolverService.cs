using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Steps;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging;

namespace PdfRequirementAssignment.Application.Services
{
    public static class MsgResolverService
    {


        private static ILogger _logger = NullLogger.Instance;

        public static void Init(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger("MsgResolverService");
        }


        private static readonly Dictionary<EMsgKey, Func<object?[], LogicResult>> _map =
            new();

        public static void Add(EMsgKey key, Func<object?[], LogicResult> generator)
        {
            _map[key] = generator;
        }

        public static LogicResult Resolve(EMsgKey key, params object?[] args)
        {
            if(args.Length>0)
             _logger.LogInformation(args[0].ToString());
            if (_map.TryGetValue(key, out var generator))
                return generator(args);

            MsgLoaderService.Load();
            if (_map.TryGetValue(key, out generator))
                return generator(args);

            throw new KeyNotFoundException($"Key '{key}' not found.");
        }
    }
}

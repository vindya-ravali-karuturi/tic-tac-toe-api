using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TicTacToe.Tests.Extensions
{
    public static class HttpContentExtension
    {
        public static StringContent AsJsonContent(this object data)
        {
            var json = JsonSerializer.Serialize(data);
            return new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );
        }
    }
}

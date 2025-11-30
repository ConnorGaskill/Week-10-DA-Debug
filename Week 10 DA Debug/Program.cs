namespace Week_10_DA_Debug
{
    public class Program
    {

        static void Main(string[] args)
        {


            // Test 1: Checking for Cycles

            var graph1 = new Dictionary<string, List<string>>
            {
                ["A"] = new List<string> { "B" },
                ["B"] = new List<string> { "C" },
                ["C"] = new List<string> { "A" }  // cycle
            };

            Console.WriteLine("Cycle Test:");
            Console.WriteLine("Expected output:\nA\nB\nC");

            Console.WriteLine("Actual Output");
            DFS("A", graph1);

            //Test 2: Branching

            var graph2 = new Dictionary<string, List<string>>
            {
                ["A"] = new List<string> { "B", "C" },
                ["B"] = new List<string> { "D" },
                ["C"] = new List<string>(),
                ["D"] = new List<string>(),
            };

            Console.WriteLine("\n\nBranching Test:");
            Console.WriteLine("Expected output:\nA\nB\nD\nC");

            Console.WriteLine("Actual Output");
            DFS("A", graph2);

        }

        void BrokenDFS(string vertex, Dictionary<string, List<string>> graph)
        {
            Console.WriteLine(vertex);
            foreach (var neighbor in graph[vertex])
            {
                // 🚨 Problem: no "visited" check, so cycles cause infinite recursion
                BrokenDFS(neighbor, graph);
            }
        }

        static void DFS(string vertex, Dictionary<string, List<string>> graph, HashSet<string> visited)
        {
            // BUG: Original code had no visited set → infinite recursion on cycles.
            // FIX: Check if vertex was already visited.


            if (visited.Contains(vertex))
                return;

            // BUG: Original code never added vertices to a visited structure.
            // FIX: Mark vertex as visited before exploring neighbors.
            visited.Add(vertex);

            Console.WriteLine(vertex);

            // BUG: Original code assumed the vertex always exists in graph.
            // FIX: Validate that the vertex exists.
            if (!graph.ContainsKey(vertex))
                throw new ArgumentException($"Vertex '{vertex}' not found in graph.");

            // BUG: Original code caused infinite recursion
            // FIX: DFS continues only on unvisited neighbors.
            foreach (var neighbor in graph[vertex])
            {
                DFS(neighbor, graph, visited);
            }
        }

        // Wrapper for calling without including the visited HashSet
        static void DFS(string start, Dictionary<string, List<string>> graph)
        {
            // BUG FIX #5:
            // Original had no null-check for graph.
            if (graph == null)
                throw new ArgumentNullException(nameof(graph));

            DFS(start, graph, new HashSet<string>());
        }

    }
}

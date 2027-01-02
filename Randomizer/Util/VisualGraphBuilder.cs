using System;
using System.Collections.Generic;
using System.IO;
using BB_Fog_Gate_Randomizer.Randomizer.Fog;
using Microsoft.Msagl.Core.Geometry;
using Microsoft.Msagl.Core.Geometry.Curves;
using Microsoft.Msagl.Core.Layout;
using Microsoft.Msagl.Core.Routing;
using Microsoft.Msagl.Drawing;
using Microsoft.Msagl.Layout.Layered;

using Edge = Microsoft.Msagl.Drawing.Edge;
using MsaglGraph = Microsoft.Msagl.Drawing.Graph;
using MsaglColor = Microsoft.Msagl.Drawing.Color;
using Node = Microsoft.Msagl.Drawing.Node;

namespace BB_Fog_Gate_Randomizer.Randomizer.Util;

public class VisualGraphBuilder
{
    private static HashSet<FogGate> _processedFogGates;
    
    public static void GenerateGraph(FogGate rootGate)
    {
        _processedFogGates = new HashSet<FogGate>();
        MsaglGraph graph = new MsaglGraph();

        graph.Attr.BackgroundColor = MsaglColor.Black;
        graph.Attr.Color = MsaglColor.White;
        graph.Attr.LayerDirection = LayerDirection.TB;
        
        graph = AddFogGate(rootGate, graph);

        GeometryGraph geometry = graph.CreateGeometryGraph();

        foreach (var node in graph.Nodes)
        {
            double width = Math.Max(90, node.LabelText.Length * 8 + 24);
            double height = 42;
            
            node.GeometryNode.BoundaryCurve = CurveFactory.CreateRectangle(width, height, new Point());
            node.Label.Width = width - 24;
            node.Label.Height = 18;
        }

        SugiyamaLayoutSettings settings = graph.CreateLayoutSettings();
        settings.NodeSeparation = 20;
        settings.LayerSeparation = 30;
        settings.EdgeRoutingSettings.EdgeRoutingMode = EdgeRoutingMode.Rectilinear;
        
        LayeredLayout layout = new LayeredLayout(geometry, settings);
        layout.Run();
        
        if (!Directory.Exists("./Spoiler Logs/"))
        {
            Directory.CreateDirectory("./Spoiler Logs/");
        }

        using FileStream stream = File.Create("./Spoiler Logs/spoiler_" + DateTime.Now.ToString("yy-MM-dd HH-mm-ss") + ".svg");
        SvgGraphWriter writer = new SvgGraphWriter(stream, graph);
        writer.Write();
    }

    private static MsaglGraph AddFogGate(FogGate gate, MsaglGraph graph)
    {
        if (_processedFogGates.Contains(gate))
        {
            //graph = AddOnlyEdges(gate, graph);
            return graph;
        }
        //if (gate.LinkedFogGate == null) return graph; //Fix
        if(_processedFogGates.Contains(gate.LinkedFogGate))
        {
            //graph = AddOnlyEdges(gate, graph);
            return graph;
        }
        
        Node node1 = graph.AddNode(gate.Name);
        Node node2 = graph.AddNode(gate.LinkedFogGate.Name);
        _processedFogGates.Add(gate);
        _processedFogGates.Add(gate.LinkedFogGate);

        string node1Requirements = RequirementSpoilerLogUtil.RequirementListToString(gate.Requirements);
        string node1Rewards = RequirementSpoilerLogUtil.RequirementListToString(gate.Rewards);
        
        string node2Requirements = RequirementSpoilerLogUtil.RequirementListToString(gate.LinkedFogGate.Requirements);
        string node2Rewards = RequirementSpoilerLogUtil.RequirementListToString(gate.LinkedFogGate.Rewards);
        
        string node1RequirementString = node1Requirements == "" ? "" : " Requirements: " + node1Requirements;
        string node1RewardsString = node1Rewards == "" ? "" : " Rewards: " + node1Rewards;
        string seperator1 = node1RewardsString != "" || node1RequirementString != "" ? " | " : "";
        
        //string node2RequirementString = node2Requirements == "" ? "" : " Requirements: " + node2Requirements;
        string node2RequirementString = "";
        string node2RewardsString = node2Rewards == "" ? "" : " Rewards: " + node2Rewards;
        string seperator2 = node2RewardsString != "" || node2RequirementString != "" ? " | " : "";

        node1.LabelText = gate.MapName.Name + ": " + gate.Name + seperator1 + $"{node1RequirementString} {node1RewardsString}";
        node2.LabelText = gate.LinkedFogGate.MapName.Name + ": " +  gate.LinkedFogGate.Name + seperator2 + $"{node2RequirementString} {node2RewardsString}";

        if (gate == FogGates.GateAfterIosefkasClinicToClinic) node1.Attr.FillColor = MsaglColor.Blue;

        if(gate.AreaEnemyList != null && gate.AreaEnemyList.IsBossFight) node1.Attr.FillColor = MsaglColor.Red;
        if(gate.LinkedFogGate.AreaEnemyList != null && gate.LinkedFogGate.AreaEnemyList.IsBossFight) node2.Attr.FillColor = MsaglColor.Red;
        Edge warpEdge = graph.AddEdge(gate.Name, gate.LinkedFogGate.Name);
        warpEdge.Attr.AddStyle(Style.Dashed);

        foreach (var neighbour in gate.LinkedFogGate.WalkNeighbours)
        {
            Edge edge = graph.AddEdge(gate.LinkedFogGate.Name, neighbour.Name);
            Console.WriteLine("Adding Edge from " + gate.LinkedFogGate.Name + " to " + neighbour.Name);
            graph = AddFogGate(neighbour, graph);
        }
        
        return graph;
    }

    private static MsaglGraph AddOnlyEdges(FogGate gate, MsaglGraph graph)
    {
        foreach (var neighbour in gate.LinkedFogGate.WalkNeighbours)
        {
            Edge edge = graph.AddEdge(gate.LinkedFogGate.Name, neighbour.Name);
        }

        return graph;
    }
}

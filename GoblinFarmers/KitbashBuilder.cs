using BepInEx;
using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;
using Jotunn.Utils;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace TestSlaveMod
{
    public static class KitbashBuilder
    {
        public static void CreatePieces()
        {




            var simpleKitbashPiece = new CustomPiece("piece_test", "ashwood_wall_2x2", "Hammer");
           //; Jotunn.Logger.LogInfo($"loaded custome piece with material {simpleKitbashPiece.Piece.GetComponent<MeshRenderer>().sharedMaterial}");
            var piece = simpleKitbashPiece.Piece;
            piece.m_icon = PrefabManager.Instance.GetPrefab("Hammer").GetComponent<ItemDrop>().m_itemData.m_shared.m_icons[0];
            simpleKitbashPiece.FixReference = true;
            PieceManager.Instance.AddPiece(simpleKitbashPiece);
            KitbashManager.Instance.AddKitbash(simpleKitbashPiece.PiecePrefab, new KitbashConfig
            {
                Layer = "piece",
                KitbashSources = new List<KitbashSourceConfig>
    {
        new KitbashSourceConfig
        {
            Name = "eye_1",
            SourcePrefab = "Ruby",
            SourcePath = "attach/model",
            Position = new Vector3(0.528f, 0.1613345f, -0.253f),
            Rotation = Quaternion.Euler(0, 180, 0f),
            Scale = new Vector3(0.02473f, 0.05063999f, 0.05064f)
        },
        new KitbashSourceConfig
        {
            Name = "eye_2",
            SourcePrefab = "Ruby",
            SourcePath = "attach/model",
            Position = new Vector3(0.528f, 0.1613345f, 0.253f),
            Rotation = Quaternion.Euler(0, 180, 0f),
            Scale = new Vector3(0.02473f, 0.05063999f, 0.05064f)
        },
        new KitbashSourceConfig
        {
            Name = "mouth",
            SourcePrefab = "draugr_bow",
            SourcePath = "attach/bow",
            Position = new Vector3(0.53336f, -0.315f, -0.001953f),
            Rotation = Quaternion.Euler(-0.06500001f, -2.213f, -272.086f),
            Scale = new Vector3(0.41221f, 0.41221f, 0.41221f)
        }
    }
            });



        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Terraria.Audio;
using NarutoItems.Content.Items;
using NarutoItems.Buffs;
using System.Numerics;
using System.Xml;
using System.Data;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using ReLogic.Content;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.GameContent;
using NarutoItems.Projectiles;


namespace NarutoItems
{
    public class EyeshadowDrawLayer : PlayerDrawLayer
    {
        private static Asset<Texture2D> eyeshadowTexture;

        public override void Load()
        {
            if (!Main.dedServ)
                eyeshadowTexture = ModContent.Request<Texture2D>("NarutoItems/Player/Eyeshadow");
        }

        public override Position GetDefaultPosition()
        {
            // 保持在 FaceAcc 之前 —— 面部饰品（如墨镜）会画在眼影之上。
            // 注意：若改成 Between(FaceAcc, MountFront)，眼影就会反过来盖住墨镜。
            return new Between(PlayerDrawLayers.Head, PlayerDrawLayers.FaceAcc);
        }

  
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            var modPlayer = drawInfo.drawPlayer.GetModPlayer<Player1>();

            if (!modPlayer.haseyeshadow)
                return false;

           

           
            Player player = drawInfo.drawPlayer;
            if(player.sleeping.isSleeping)
            {
                return false;
            }

            // 版本 3 起，这里【不再】判断 ArmorIDs.Head.Sets.DrawHead。
            // 全罩头盔时照画不误，由头盔自己盖上来（真遮挡），
            // 这样带透明面罩开口的头盔也能正确露出眼影。
            return true;
        }



        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            if (drawInfo.shadow != 0f) return;

            Player player = drawInfo.drawPlayer;
            var modPlayer = player.GetModPlayer<Player1>();

            if (eyeshadowTexture == null) return;

           
            Microsoft.Xna.Framework.Vector2 drawPos = player.MountedCenter - Main.screenPosition;

           
            drawPos.Y += player.gfxOffY;
            drawPos += player.headPosition;
            drawPos += player.GetFaceHeadOffsetFromHelmet();

            if(player.sitting.isSitting )
            {
                drawPos += player.sitting.offsetForSeat;
                drawPos.Y -= 4f;
            }

          
            float eyeX = player.direction == 1 ? 1.5f : -2.5f;
            float eyeY = -8f;
            drawPos += new Microsoft.Xna.Framework.Vector2(eyeX, eyeY);
         

            // 有染料时用纯白基色，让染料的着色器完全决定眼影颜色
            bool hasDye = modPlayer.eyeshadowShader > 0;

            DrawData drawData = new DrawData(
                eyeshadowTexture.Value,
                drawPos,
                null,
                hasDye ? Color.White : modPlayer.eyeshadowcolor,
                drawInfo.rotation,                    
                eyeshadowTexture.Size() * 0.5f,
                1f,
                player.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
                0
            );
            
            // 注意：DrawData 第 9 个构造参数是 inactiveLayerDepth，不是 shader。
            // shader 必须在构造完成后单独赋值，Terraria 渲染时才会套用染料着色器。
            drawData.shader = modPlayer.eyeshadowShader;

            // 版本 3：不再追加到缓存末尾，而是插到【脸之后、头盔之前】。
            // 这样头盔会真正盖住眼影（真遮挡），而不是被眼影盖住。
            drawInfo.DrawDataCache.Insert(FindEyeshadowInsertIndex(drawInfo, player), drawData);
        }

        /// <summary>
        /// 计算眼影应插入的下标，目标是【脸之后、头盔之前】。
        /// 反向扫描绘制缓存尾部，用头盔贴图引用定位；找不到就退化为追加到末尾。
        /// </summary>
        private static int FindEyeshadowInsertIndex(PlayerDrawSet drawInfo, Player player)
        {
            int count = drawInfo.DrawDataCache.Count;

            if (player.head <= 0 || player.head >= TextureAssets.ArmorHead.Length)
                return count;   // 裸头：脸之后就是末尾

            Texture2D helmetTexture = TextureAssets.ArmorHead[player.head].Value;
            int insertAt = count;
            bool foundHelmet = false;

            // 最多回看 32 条，避免缓存很长时无谓地全量扫描。
            int lowest = Math.Max(0, count - 32);
            for (int i = count - 1; i >= lowest; i--)
            {
                if (drawInfo.DrawDataCache[i].texture == helmetTexture)
                {
                    insertAt = i;        // 记住最靠前的头盔条目
                    foundHelmet = true;
                }
                else if (foundHelmet)
                {
                    break;               // 再往前一条就是脸，到此为止
                }
            }

            return insertAt;
        }
    }
}
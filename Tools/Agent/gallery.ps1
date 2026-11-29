param([int]$scale = 5)
# Monta uma galeria temporária de bonecos (Play mode), só para captura.
$S = "$env:TEMP\claude\bcd57c5a9d92dd5b\d0242005-2dc4-4fea-be30-9776edcacda5\scratchpad"
$code = @"
var old = UnityEngine.GameObject.Find(\"__Gallery\"); if (old != null) UnityEngine.Object.Destroy(old);
var go = new UnityEngine.GameObject(\"__Gallery\"); var cv = go.AddComponent<UnityEngine.Canvas>(); cv.renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 5000;
var bg = new UnityEngine.GameObject(\"Bg\"); bg.transform.SetParent(go.transform, false); var bi = bg.AddComponent<UnityEngine.UI.Image>(); bi.color = new UnityEngine.Color(0.16f,0.18f,0.21f,1); var br = bi.rectTransform; br.anchorMin = UnityEngine.Vector2.zero; br.anchorMax = UnityEngine.Vector2.one; br.offsetMin = br.offsetMax = UnityEngine.Vector2.zero;
var poses = new KanbanFactory.UI.Pose[] { KanbanFactory.UI.Pose.Idle, KanbanFactory.UI.Pose.Work, KanbanFactory.UI.Pose.Happy, KanbanFactory.UI.Pose.Tired };
int s = $scale; int n = 0;
for (int i = 0; i < 31; i++) {
  int member = i == 30 ? 999 : i;
  var area = i % 2 == 0 ? (KanbanFactory.Gameplay.Skill?)KanbanFactory.Gameplay.Skill.Development : KanbanFactory.Gameplay.Skill.Testing;
  var im = new UnityEngine.GameObject(\"P\" + i); im.transform.SetParent(go.transform, false); var img = im.AddComponent<UnityEngine.UI.Image>();
  img.sprite = KanbanFactory.UI.Crew.Get(member, poses[i % 4], i % 3 == 0 ? 1 : 0, area);
  var r = img.rectTransform; r.anchorMin = r.anchorMax = new UnityEngine.Vector2(0, 1); r.pivot = new UnityEngine.Vector2(0, 1);
  r.sizeDelta = new UnityEngine.Vector2(16 * s, 20 * s); r.anchoredPosition = new UnityEngine.Vector2(20 + (i % 11) * (16 * s + 12), -20 - (i / 11) * (20 * s + 16)); n++;
}
return \"ok \" + n;
"@
& "$S\eval.ps1" $code

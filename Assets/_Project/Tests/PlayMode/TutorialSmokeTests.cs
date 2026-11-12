using System.Collections;
using KanbanFactory.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace KanbanFactory.Tests
{
    /// <summary>Fumaça do Tutorial (ADR-0028, ADR-0038): o mentor fala, CONTINUAR avança e o passo seguinte pede a ação.</summary>
    public class TutorialSmokeTests
    {
        [SetUp]
        public void UseLessonOne()
        {
            Storage.Use(new MemoryStorage());
            GameSession.OfficeRun = false;
            GameSession.TutorialLesson = 0;
        }

        [TearDown]
        public void Restore() => GameSession.TutorialLesson = -1;

        [UnityTest]
        public IEnumerator Mentor_SpeaksAndThenAsksForTheFirstMove()
        {
            SceneManager.LoadScene(GameSession.GameScene);
            yield return null;
            yield return null;
            Assert.IsTrue(IsActive("Dialogue"), "A lição abre com o mentor.");

            // Duas falas: PRÓXIMO e depois CONTINUAR. O botão só aparece quando a fala termina de ser escrita.
            for (int i = 0; i < 5 && TaskText().Length == 0; i++)
            {
                Click("DialogueNext", optional: true);
                yield return new WaitForSecondsRealtime(3f);
            }

            StringAssert.Contains("A FAZER", TaskText(), "O passo 2 pede para puxar T1 para A Fazer.");
        }

        static string TaskText()
        {
            var go = GameObject.Find("Dialogue/Task");
            return go != null ? go.GetComponent<Text>().text : "";
        }

        static void Click(string name, bool optional = false)
        {
            foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (b.name != name) continue;

                b.onClick.Invoke();
                return;
            }
            if (!optional) Assert.Fail("Botão não encontrado: " + name);
        }

        static bool IsActive(string objectName)
        {
            var go = GameObject.Find(objectName);
            return go != null && go.activeInHierarchy;
        }
    }
}

"""Tests for the scraper's frontmatter property handling. Run with `python -m unittest` in this folder."""

import tempfile
import unittest
from pathlib import Path
from unittest import mock

import scrape


class ReadPropertyTests(unittest.TestCase):
    def test_reads_a_plain_value(self):
        self.assertEqual(scrape.read_property("dailyProblemUtcDate: 2026-10-09\n", "dailyProblemUtcDate"), ["2026-10-09"])

    def test_reads_a_quoted_plain_value(self):
        self.assertEqual(scrape.read_property('dailyProblemUtcDate: "2026-10-09"\n', "dailyProblemUtcDate"), ["2026-10-09"])

    def test_reads_a_block_list(self):
        fm = "a: 1\ndailyProblemUtcDate:\n  - 2026-10-09\n  - 2026-11-01\nb: 2\n"
        self.assertEqual(scrape.read_property(fm, "dailyProblemUtcDate"), ["2026-10-09", "2026-11-01"])

    def test_reads_a_flow_list(self):
        self.assertEqual(scrape.read_property("dailyProblemUtcDate: [2026-10-09, 2026-11-01]\n", "dailyProblemUtcDate"),
                         ["2026-10-09", "2026-11-01"])

    def test_reads_both_keyword_names(self):
        fm = 'keyword: "[A](<a.md>)"\nkeywords:\n  - "[B](<b.md>)"\n'
        self.assertEqual(scrape.read_property(fm, "keyword", "keywords"), ["[A](<a.md>)", "[B](<b.md>)"])

    def test_singular_name_does_not_match_the_plural(self):
        self.assertEqual(scrape.read_property('keywords:\n  - "[B](<b.md>)"\n', "keyword"), [])

    def test_missing_property_reads_empty(self):
        self.assertEqual(scrape.read_property("a: 1\n", "dailyProblemUtcDate"), [])


class WritePropertyTests(unittest.TestCase):
    def test_one_value_is_a_plain_string(self):
        self.assertEqual(scrape.write_property("a: 1\n", "dailyProblemUtcDate", ["2026-10-09"]),
                         "a: 1\ndailyProblemUtcDate: 2026-10-09\n")

    def test_several_values_are_a_block_list(self):
        self.assertEqual(scrape.write_property("a: 1\n", "dailyProblemUtcDate", ["2026-10-09", "2026-11-01"]),
                         "a: 1\ndailyProblemUtcDate:\n  - 2026-10-09\n  - 2026-11-01\n")

    def test_replaces_a_plain_value_in_place(self):
        fm = "a: 1\ndailyProblemUtcDate: 2026-10-09\nb: 2\n"
        self.assertEqual(scrape.write_property(fm, "dailyProblemUtcDate", ["2026-10-09", "2026-11-01"]),
                         "a: 1\ndailyProblemUtcDate:\n  - 2026-10-09\n  - 2026-11-01\nb: 2\n")

    def test_collapses_a_list_of_one_to_a_plain_value(self):
        fm = "a: 1\ndailyProblemUtcDate:\n  - 2026-10-09\nb: 2\n"
        self.assertEqual(scrape.write_property(fm, "dailyProblemUtcDate", ["2026-10-09"]),
                         "a: 1\ndailyProblemUtcDate: 2026-10-09\nb: 2\n")

    def test_renames_the_old_key_and_never_leaves_both(self):
        fm = 'a: 1\nkeywords:\n  - "[A](<a.md>)"\nb: 2\nkeyword: "[B](<b.md>)"\n'
        result = scrape.write_property(fm, "keyword", ["[A](<a.md>)", "[B](<b.md>)"], "keywords", quote=True)
        self.assertEqual(result, 'a: 1\nkeyword:\n  - "[A](<a.md>)"\n  - "[B](<b.md>)"\nb: 2\n')

    def test_no_values_removes_the_property(self):
        self.assertEqual(scrape.write_property("a: 1\nkeywords:\n  - x\nb: 2\n", "keyword", [], "keywords"), "a: 1\nb: 2\n")


class GenerateProblemMarkdownTests(unittest.TestCase):
    DETAIL = {
        "questionFrontendId": "7",
        "title": "Reverse Integer",
        "titleSlug": "reverse-integer",
        "difficulty": "MEDIUM",
        "content": None,
    }

    def test_premium_problem_writes_a_singular_keyword_string(self):
        md = scrape.generate_problem_markdown({**self.DETAIL, "isPaidOnly": True})
        self.assertIn('\nkeyword: "[Premium](<../../Tags/Premium.md>)"\n', md)
        self.assertNotIn("keywords", md)

    def test_free_problem_writes_no_keyword(self):
        md = scrape.generate_problem_markdown({**self.DETAIL, "isPaidOnly": False})
        self.assertNotIn("keyword", md)


class BackfillDailyTests(unittest.TestCase):
    def run_backfill(self, frontmatter, daily_dates):
        with tempfile.TemporaryDirectory() as tmp:
            problems_dir = Path(tmp)
            (problems_dir / "00").mkdir()
            note = problems_dir / "00" / "0007 Reverse Integer.md"
            note.write_text("---\n" + frontmatter + "---\n\n# 0007 Reverse Integer\n", encoding="utf-8")
            daily = [{"date": d, "question": {"questionFrontendId": "7"}} for d in daily_dates]
            with mock.patch.object(scrape, "PROBLEMS_DIR", problems_dir), \
                    mock.patch.object(scrape, "DAILY_WEEKLY_CACHE_FILE", problems_dir / "cache.json"), \
                    mock.patch.object(scrape, "load_session_cookie", return_value="cookie"), \
                    mock.patch.object(scrape, "fetch_daily_and_weekly_challenges",
                                      side_effect=lambda y, m: ([e for e in daily if e["date"].startswith(f"{y}-{m:02d}")], [])), \
                    mock.patch.object(scrape.time, "sleep"), \
                    mock.patch("builtins.print"):
                scrape.backfill_daily_weekly()
            text = note.read_text(encoding="utf-8")
        return text.split("---\n")[1]

    def test_first_date_is_written_as_a_plain_date(self):
        fm = self.run_backfill("title: x\n", ["2025-03-04"])
        self.assertIn("dailyProblemUtcDate: 2025-03-04\n", fm)

    def test_plain_date_already_present_is_not_duplicated(self):
        original = "title: x\ndailyProblemUtcDate: 2025-03-04\nmtime: old\n"
        fm = self.run_backfill(original, ["2025-03-04"])
        self.assertEqual(fm, original)

    def test_second_date_turns_a_plain_date_into_a_list(self):
        fm = self.run_backfill("title: x\ndailyProblemUtcDate: 2025-03-04\n", ["2025-03-04", "2026-01-02"])
        self.assertIn("dailyProblemUtcDate:\n  - 2025-03-04\n  - 2026-01-02\n", fm)
        self.assertEqual(fm.count("dailyProblemUtcDate"), 1)

    def test_new_date_extends_an_existing_list(self):
        fm = self.run_backfill("title: x\ndailyProblemUtcDate:\n  - 2025-03-04\n  - 2025-05-06\n",
                               ["2025-03-04", "2025-05-06", "2026-01-02"])
        self.assertIn("dailyProblemUtcDate:\n  - 2025-03-04\n  - 2025-05-06\n  - 2026-01-02\n", fm)


if __name__ == "__main__":
    unittest.main()

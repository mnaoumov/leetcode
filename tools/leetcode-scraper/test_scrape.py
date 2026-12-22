"""Tests for the scraper's frontmatter property handling. Run with `python -m unittest` in this folder."""

import os
import re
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


class ContestResultLinkTests(unittest.TestCase):
    def result_targets(self):
        problems = [
            {"number": "1", "title": "Two Sum", "credit": 3, "question_id": 1},
            {"number": "2", "title": "Add Two Numbers", "credit": 4, "question_id": 2},
        ]
        md = scrape.generate_contest_markdown("Weekly Contest 1", "weekly-contest-1", "2026-12-06", problems,
                                              my_ranking={"my_rank": None, "my_solved": [1]})
        return re.findall(r'My result: "\[([^\]]+)\]\(<([^>]+)>\)"', md)

    def test_results_link_the_tag_notes_two_folders_up(self):
        self.assertEqual(self.result_targets(), [("Solved", "../../Tags/Solved.md"),
                                                 ("Did not solve", "../../Tags/Did not solve.md")])

    def test_result_links_resolve_from_every_contest_folder(self):
        for contest_dir in (scrape.WEEKLY_DIR, scrape.BIWEEKLY_DIR):
            for result, target in self.result_targets():
                resolved = Path(os.path.normpath(contest_dir / target))
                self.assertEqual(resolved, scrape.LEETCODE_DIR / "Tags" / f"{result}.md")

    def test_backfill_writes_the_same_link_as_a_new_note(self):
        self.assertEqual(scrape.contest_result_link("Did not solve", "Did not solve"),
                         '"[Did not solve](<../../Tags/Did not solve.md>)"')


class ContestFrontmatterTests(unittest.TestCase):
    def test_contest_note_stores_its_times_as_ctime_and_mtime(self):
        md = scrape.generate_contest_markdown("Weekly Contest 1", "weekly-contest-1", "2026-12-06", [])
        frontmatter = md.split("---\n")[1]
        keys = re.findall(r"^([^\s:][^:]*):", frontmatter, re.MULTILINE)
        self.assertEqual(keys[:3], ["ctime", "mtime", "title"])
        self.assertNotIn("created", keys)
        self.assertNotIn("updated", keys)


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


class SyncSolvedDatesTests(unittest.TestCase):
    def run_sync(self, frontmatter, date="2025-03-04"):
        with tempfile.TemporaryDirectory() as tmp:
            problems_dir = Path(tmp)
            (problems_dir / "00").mkdir()
            note = problems_dir / "00" / "0007 Reverse Integer.md"
            note.write_text("---\n" + frontmatter + "---\n\n# 0007 Reverse Integer\n", encoding="utf-8")
            cache = problems_dir / "solved.json"
            cache.write_text('{"reverse-integer": "%s"}' % date, encoding="utf-8")
            with mock.patch.object(scrape, "PROBLEMS_DIR", problems_dir), \
                    mock.patch.object(scrape, "SOLVED_CACHE_FILE", cache), \
                    mock.patch.object(scrape, "fetch_solved_slugs", return_value={7: "reverse-integer"}), \
                    mock.patch.object(scrape.time, "sleep"), \
                    mock.patch("builtins.print"):
                scrape.sync_solved_dates()
            text = note.read_text(encoding="utf-8")
        return text.split("---\n")[1]

    def test_missing_date_is_written_after_source(self):
        fm = self.run_sync("title: x\nsource: y\nmtime: old\n")
        self.assertTrue(fm.startswith("title: x\nsource: y\nsolutionDate: 2025-03-04\n"))

    def test_plain_date_already_present_is_left_alone(self):
        original = "title: x\nsolutionDate: 2025-03-04\nmtime: old\n"
        self.assertEqual(self.run_sync(original), original)

    def test_list_holding_the_date_gets_no_second_key(self):
        original = "title: x\nsolutionDate:\n  - 2024-01-02\n  - 2025-03-04\nmtime: old\n"
        self.assertEqual(self.run_sync(original), original)

    def test_list_without_the_date_is_reported_not_duplicated(self):
        original = "title: x\nsolutionDate:\n  - 2024-01-02\n  - 2024-05-06\nmtime: old\n"
        self.assertEqual(self.run_sync(original), original)

    def test_empty_key_is_filled_in_place(self):
        fm = self.run_sync("title: x\nsolutionDate:\nsource: y\nmtime: old\n")
        self.assertTrue(fm.startswith("title: x\nsolutionDate: 2025-03-04\nsource: y\n"))
        self.assertEqual(fm.count("solutionDate"), 1)


def badge(category, date, name,gif="https://assets.leetcode.com/x/b.gif", icon=None):
    return {"category": category, "creationDate": date, "displayName": name,
            "medal": {"config": {"iconGif": gif}} if gif else None, "icon": icon}


class BadgeLabelTests(unittest.TestCase):
    def test_daily_medal_is_its_month(self):
        self.assertEqual(scrape.badge_label(badge("DCC", "2026-11-30", "Nov LeetCoding Challenge")), "2026-11")

    def test_daily_medal_dated_the_next_month_keeps_its_own_month(self):
        self.assertEqual(scrape.badge_label(badge("DCC", "2026-11-01", "Oct LeetCoding Challenge")), "2026-10")

    def test_december_medal_dated_in_january_keeps_its_year(self):
        self.assertEqual(scrape.badge_label(badge("DCC", "2027-01-01", "Dec LeetCoding Challenge")), "2026-12")

    def test_annual_badge_drops_the_word_badge(self):
        self.assertEqual(scrape.badge_label(badge("ANNUAL", "2026-11-17", "Annual Badge 2026")), "Annual 2026")
        self.assertEqual(scrape.badge_label(badge("ANNUAL", "2026-07-30", "200 Days Badge 2026")), "200 Days 2026")

    def test_submission_badge_drops_the_word_badge(self):
        self.assertEqual(scrape.badge_label(badge("SUBMISSION", "2025-06-12", "1000 Days Badge")), "1000 Days")

    def test_other_badges_keep_their_name(self):
        self.assertEqual(scrape.badge_label(badge("COMPETITION", "2026-05-06", "Knight")), "Knight")


class BadgeImageUrlTests(unittest.TestCase):
    def test_prefers_the_gif(self):
        self.assertEqual(scrape.badge_image_url(badge("DCC", "2026-11-30", "x", icon="/static/i.png")),
                         "https://assets.leetcode.com/x/b.gif")

    def test_falls_back_to_the_icon_made_absolute(self):
        self.assertEqual(scrape.badge_image_url(badge("DCC", "2026-11-30", "x", gif=None, icon="/static/i.png")),
                         "https://leetcode.com/static/i.png")


BADGES_NOTE = """---
title: Badges
mtime: 2026-01-01T00:00:00-06:00
---

# Badges

## Competition Medals

- 2026-05-06 [Knight](<./!!files/Badges/old000000001.gif>) (first earned 2025-11-20)

## Annual Badges

- 2026-11-17 [Annual 2026](<./!!files/Badges/old000000002.gif>)
- 2026-02-20 [50 Days 2026](<./!!files/Badges/old000000003.gif>)

## Daily Medals

- 2026-10-01 [2026-09](<./!!files/Badges/old000000004.gif>)
"""


class SyncBadgesTests(unittest.TestCase):
    def run_sync(self, badges, note=BADGES_NOTE):
        with tempfile.TemporaryDirectory() as tmp:
            note_path = Path(tmp) / "Badges.md"
            files_dir = Path(tmp) / "!!files" / "Badges"
            note_path.write_text(note, encoding="utf-8", newline="\n")
            downloads = []
            with mock.patch.object(scrape, "BADGES_NOTE", note_path), \
                    mock.patch.object(scrape, "BADGES_FILES_DIR", files_dir), \
                    mock.patch.object(scrape, "fetch_badges", return_value=badges), \
                    mock.patch.object(scrape, "download_badge_image",
                                      side_effect=lambda url, path: (downloads.append((url, path.name)),
                                                                     path.write_bytes(b"img"))), \
                    mock.patch("builtins.print"):
                scrape.sync_badges()
            return note_path.read_bytes().decode("utf-8"), downloads

    def test_nothing_new_leaves_the_note_untouched(self):
        text, downloads = self.run_sync([badge("COMPETITION", "2026-05-06", "Knight"),
                                         badge("ANNUAL", "2026-11-17", "Annual Badge 2026"),
                                         badge("DCC", "2026-10-01", "Sep LeetCoding Challenge")])
        self.assertEqual(text, BADGES_NOTE)
        self.assertEqual(downloads, [])

    def test_new_badge_goes_in_date_order_with_a_random_file(self):
        text, downloads = self.run_sync([badge("ANNUAL", "2026-04-12", "100 Days Badge 2026",
                                               gif="https://assets.leetcode.com/x/100.GIF")])
        self.assertEqual(len(downloads), 1)
        url, filename = downloads[0]
        self.assertEqual(url, "https://assets.leetcode.com/x/100.GIF")
        self.assertRegex(filename, r"^[a-z0-9]{12}\.gif$")
        self.assertIn("- 2026-11-17 [Annual 2026](<./!!files/Badges/old000000002.gif>)\n"
                      f"- 2026-04-12 [100 Days 2026](<./!!files/Badges/{filename}>)\n"
                      "- 2026-02-20 [50 Days 2026](<./!!files/Badges/old000000003.gif>)\n", text)
        self.assertNotIn("mtime: 2026-01-01T00:00:00-06:00", text)
        self.assertNotIn("\r", text)

    def test_newest_badge_goes_first(self):
        text, downloads = self.run_sync([badge("DCC", "2026-12-31", "Dec LeetCoding Challenge")])
        filename = downloads[0][1]
        self.assertIn(f"## Daily Medals\n\n- 2026-12-31 [2026-12](<./!!files/Badges/{filename}>)\n"
                      "- 2026-10-01 [2026-09]", text)

    def test_existing_lines_are_never_changed(self):
        text, _ = self.run_sync([badge("COMPETITION", "2026-12-01", "Knight"),
                                 badge("DCC", "2026-11-01", "Oct LeetCoding Challenge")])
        for line in BADGES_NOTE.split("\n")[6:]:
            self.assertIn(line + "\n", text)
        self.assertEqual(text.count("[Knight]"), 1)

    def test_a_missing_section_is_added_in_its_place(self):
        text, downloads = self.run_sync([badge("SUBMISSION", "2025-06-12", "1000 Days Badge")])
        filename = downloads[0][1]
        self.assertIn("(first earned 2025-11-20)\n\n## Submission Days\n\n"
                      f"- 2025-06-12 [1000 Days](<./!!files/Badges/{filename}>)\n\n## Annual Badges\n", text)

    def test_an_unknown_category_gets_a_section_at_the_end(self):
        text, downloads = self.run_sync([badge("NEW_KIND", "2026-12-01", "Something")])
        filename = downloads[0][1]
        self.assertTrue(text.endswith(f"- 2026-10-01 [2026-09](<./!!files/Badges/old000000004.gif>)\n\n"
                                      f"## New Kind\n\n- 2026-12-01 [Something](<./!!files/Badges/{filename}>)\n"))


if __name__ == "__main__":
    unittest.main()

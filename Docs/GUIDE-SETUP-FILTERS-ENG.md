# Guide for filters settings

## Standard filters in Desktop

On the **Filters** page, select **Standard filters** and confirm. For a new set, the app enables five rules: a **1 GB inclusive** limit (1,073,741,824 bytes), three allowed extension categories, and an animation block.

| Category | Allowed extensions |
| --- | --- |
| Photos | `.jpg`, `.jpeg`, `.png`, `.bmp`, `.tif`, `.tiff`, `.heic`, `.heif` |
| Books | `.pdf`, `.epub`, `.fb2`, `.mobi`, `.azw`, `.azw3`, `.djvu`, `.djv` |
| Text files | `.txt`, `.md`, `.rtf`, `.csv`, `.log` |

A file must match at least one enabled category. Turning off all three removes the category restriction. The app compares full extensions without regard to case. The separate block rejects `.gif`, `.apng`, `.tgs`, and documents marked animated by Telegram, even when a category allows them. The app detects animations from the extension and Telegram metadata.

When upgrading an older set, the three categories and the animation block replace the combined rule and inherit its enabled state. The previous standard limit of 100 MB is updated to 1 GB. Other saved limit values are preserved. Applying the new set again keeps the settings of rules already present. Other enabled filters also apply to downloads.

## Managing filters

In Desktop, use the switch in each filter row to enable or disable that rule. The app saves the setting immediately and applies it the next time parsing starts.

Select **Create filter**, enter a name, and enter allowed extensions separated by commas (for example, `.jpg, .pdf, .txt`) and a maximum file size with a unit. Set at least one of these two conditions. If you set both, files must meet both conditions. Choose whether to enable the rule and select **Save**.

To change a rule, double-click its row or select it and choose **Edit filter**. The form for creating or editing a rule opens in a small dialog over the list, with **Save** and **Cancel** at the bottom. To remove a rule from storage, select it, choose **Delete filter**, and confirm. Changes apply the next time parsing starts.

View filters -- list of all filters
Add filter -- add new filter
Edit filter -- edit exists filter
Remove filter -- remove exists filter
Reset filter -- remove all exists filters

## Example of add filter type `Single name`
Set name: develop
Set mask: c*#

## Example of add filter type `Single extension`
Set name: book
Set mask: pdf

## Example of add filter type `Multi name`
Set name: develops
Set mask: c*#, python

## Example of add filter type `Multi extension`
Set name: books
Set mask: epub, fb2, pdf

## Example of add filter type `File minimum size`
Set name: min 1 mb
Set file size type: MBytes
File minimum size: 1

## Example of add filter type `File maximum size`
Set name: max 2 gb
Set file size type: GBytes
File maximum size: 2

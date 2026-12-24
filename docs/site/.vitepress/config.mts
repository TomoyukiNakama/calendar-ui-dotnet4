import { defineConfig, type DefaultTheme } from 'vitepress'

// The documentation site of CalendarUI: English at /, Japanese at /ja/.
// The two languages have the same pages at the same paths; the sidebar below is the table of contents of both.
const repository = 'https://github.com/TomoyukiNakama/calendar-ui-dotnet4'

/** One sidebar entry: path without the language prefix, English title, Japanese title. */
type Page = [path: string, en: string, ja: string]
type Group = { en: string; ja: string; collapsed?: boolean; pages: Page[] }

const groups: Group[] = [
  {
    en: 'Getting started', ja: 'はじめに',
    pages: [
      ['/guide/', 'What is CalendarUI', 'CalendarUI とは'],
      ['/guide/installation', 'Installation', 'インストール'],
      ['/guide/avalonia', 'Quick start: Avalonia', 'クイック スタート: Avalonia'],
      ['/guide/winforms', 'Quick start: WinForms', 'クイック スタート: WinForms'],
      ['/guide/wpf', 'Quick start: WPF', 'クイック スタート: WPF'],
    ],
  },
  {
    en: 'Tutorial', ja: 'チュートリアル',
    pages: [
      ['/tutorial/', 'About the tutorial', 'チュートリアルについて'],
      ['/tutorial/01-events', '1. Show events', '1. イベントを表示する'],
      ['/tutorial/02-views', '2. Views and the toolbar', '2. ビューとツールバー'],
      ['/tutorial/03-clicks', '3. React to clicks', '3. クリックに反応する'],
      ['/tutorial/04-editing', '4. Drag, resize and select', '4. ドラッグ・リサイズ・選択'],
      ['/tutorial/05-data', '5. Keep your data in sync', '5. データと同期する'],
      ['/tutorial/06-loading', '6. Load events on demand', '6. 必要な分だけ読み込む'],
      ['/tutorial/07-resources', '7. Resources', '7. リソース'],
      ['/tutorial/08-appearance', '8. Theme and language', '8. テーマと言語'],
    ],
  },
  {
    en: 'Examples', ja: '例',
    pages: [['/examples/', 'All examples', '例の一覧']],
  },
  {
    en: 'Examples: views', ja: '例: ビュー', collapsed: true,
    pages: [
      ['/examples/month-view', 'Month view', '月ビュー'],
      ['/examples/week-view', 'Week view', '週ビュー'],
      ['/examples/day-view', 'Day view', '日ビュー'],
      ['/examples/list-view', 'List view', 'リスト ビュー'],
      ['/examples/timeline', 'Timeline', 'タイムライン'],
      ['/examples/custom-view', 'Custom view', '独自のビュー'],
      ['/examples/toolbar-buttons', 'Toolbar buttons', 'ツールバーのボタン'],
      ['/examples/valid-range', 'Valid range', '移動できる範囲'],
      ['/examples/week-numbers', 'Week numbers', '週番号'],
      ['/examples/highlighted-dates', 'Highlighted dates', '日付の強調'],
    ],
  },
  {
    en: 'Examples: events', ja: '例: イベント', collapsed: true,
    pages: [
      ['/examples/event-colors', 'Event colors', 'イベントの色'],
      ['/examples/background-events', 'Background events', '背景イベント'],
      ['/examples/event-sources', 'Event sources', 'イベントソース'],
      ['/examples/event-filter', 'Filter and order events', 'イベントの絞り込みと並び順'],
      ['/examples/custom-event-content', 'Custom event content', 'イベントの表示を変える'],
    ],
  },
  {
    en: 'Examples: interaction', ja: '例: 操作', collapsed: true,
    pages: [
      ['/examples/click-events', 'Click events', 'クリック'],
      ['/examples/select-to-create', 'Select to create', '選択して予定を作る'],
      ['/examples/drag-and-resize', 'Drag and resize', 'ドラッグとリサイズ'],
      ['/examples/drag-constraints', 'Drag constraints', 'ドラッグの制約'],
      ['/examples/confirm-and-revert', 'Confirm and revert', '確認して取り消す'],
    ],
  },
  {
    en: 'Examples: resources', ja: '例: リソース', collapsed: true,
    pages: [
      ['/examples/resource-columns', 'Resource columns', 'リソースの列'],
      ['/examples/resource-timeline', 'Resource timeline', 'リソース タイムライン'],
      ['/examples/nested-resources', 'Nested resources', '入れ子のリソース'],
      ['/examples/drag-between-resources', 'Drag between resources', 'リソース間のドラッグ'],
      ['/examples/filter-resources', 'Filter resources', 'リソースの絞り込み'],
    ],
  },
  {
    en: 'Examples: appearance', ja: '例: 見た目', collapsed: true,
    pages: [
      ['/examples/dark-theme', 'Dark and custom themes', 'ダーク テーマと独自のテーマ'],
      ['/examples/locale', 'Locale', '言語と地域'],
      ['/examples/date-formats', 'Date formats', '日付の書式'],
    ],
  },
  {
    en: 'Options', ja: 'オプション', collapsed: true,
    pages: [
      ['/options/', 'Setting options', 'オプションの設定方法'],
      ['/options/date-navigation', 'Date and navigation', '日付と移動'],
      ['/options/view-toolbar', 'View and toolbar', 'ビューとツールバー'],
      ['/options/events', 'Events', 'イベント'],
      ['/options/day-grid', 'Day grid', '日グリッド'],
      ['/options/time-grid', 'Time grid', '時間グリッド'],
      ['/options/list', 'List', 'リスト'],
      ['/options/timeline', 'Timeline', 'タイムライン'],
      ['/options/resources', 'Resources', 'リソース'],
      ['/options/interaction', 'Interaction', '操作'],
      ['/options/locale-formats', 'Locale and formats', 'ロケールと書式'],
    ],
  },
  {
    en: 'Methods and notifications', ja: 'メソッドと通知', collapsed: true,
    pages: [
      ['/reference/methods', 'Methods', 'メソッド'],
      ['/reference/notifications', 'Notifications', '通知'],
    ],
  },
  {
    en: 'Objects', ja: 'オブジェクト', collapsed: true,
    pages: [
      ['/reference/event-object', 'Event', 'イベント'],
      ['/reference/resource-object', 'Resource', 'リソース'],
      ['/reference/duration-object', 'Duration', '時間の長さ'],
      ['/reference/date-format-object', 'Date format', '日付の書式'],
      ['/reference/view-object', 'View', 'ビュー'],
    ],
  },
  {
    en: 'More', ja: 'そのほか',
    pages: [
      ['/more/theming', 'Theming', 'テーマと見た目'],
      ['/more/designer', 'Designer support', 'デザイナー'],
      ['/more/ui-differences', 'Differences between the UIs', 'UI による違い'],
      ['/more/troubleshooting', 'Troubleshooting', '困ったときは'],
      ['/more/changelog', 'Changelog', '変更履歴'],
    ],
  },
]

function sidebar(language: 'en' | 'ja'): DefaultTheme.SidebarItem[] {
  const prefix = language === 'ja' ? '/ja' : ''
  return groups.map(group => ({
    text: group[language],
    collapsed: group.collapsed,
    items: group.pages.map(([path, en, ja]) => ({ text: language === 'ja' ? ja : en, link: prefix + path })),
  }))
}

function nav(language: 'en' | 'ja'): DefaultTheme.NavItem[] {
  const prefix = language === 'ja' ? '/ja' : ''
  const text = language === 'ja'
    ? ['はじめに', 'チュートリアル', '例', 'オプション']
    : ['Getting started', 'Tutorial', 'Examples', 'Options']
  return [
    { text: text[0], link: prefix + '/guide/', activeMatch: '/guide/' },
    { text: text[1], link: prefix + '/tutorial/', activeMatch: '/tutorial/' },
    { text: text[2], link: prefix + '/examples/', activeMatch: '/examples/' },
    { text: text[3], link: prefix + '/options/', activeMatch: '/(options|reference)/' },
  ]
}

export default defineConfig({
  title: 'CalendarUI',
  base: '/calendar-ui-dotnet4/',
  cleanUrls: true,
  lastUpdated: false,
  srcExclude: ['README.md'],
  markdown: { theme: { light: 'github-light', dark: 'github-dark' } },
  themeConfig: {
    socialLinks: [{ icon: 'github', link: repository }],
    search: {
      provider: 'local',
      options: {
        locales: {
          ja: {
            translations: {
              button: { buttonText: '検索', buttonAriaLabel: '検索' },
              modal: {
                noResultsText: '見つかりませんでした:',
                resetButtonTitle: '消去',
                footer: { selectText: '開く', navigateText: '移動', closeText: '閉じる' },
              },
            },
          },
        },
      },
    },
  },
  locales: {
    root: {
      label: 'English',
      lang: 'en',
      description: 'Event calendar controls for .NET Framework 4.8 and .NET 10: Avalonia, WinForms and WPF.',
      themeConfig: {
        nav: nav('en'),
        sidebar: sidebar('en'),
        outline: { level: [2, 3] },
        footer: { message: 'Released under the MIT License.' },
      },
    },
    ja: {
      label: '日本語',
      lang: 'ja',
      description: '.NET Framework 4.8 と .NET 10 で動くイベント カレンダー コントロール（Avalonia・WinForms・WPF）。',
      themeConfig: {
        nav: nav('ja'),
        sidebar: sidebar('ja'),
        outline: { level: [2, 3], label: 'このページの内容' },
        docFooter: { prev: '前のページ', next: '次のページ' },
        darkModeSwitchLabel: '表示',
        lightModeSwitchTitle: 'ライト テーマに切り替える',
        darkModeSwitchTitle: 'ダーク テーマに切り替える',
        sidebarMenuLabel: 'メニュー',
        returnToTopLabel: '先頭へ戻る',
        langMenuLabel: '言語',
        footer: { message: 'MIT ライセンスで公開しています。' },
      },
    },
  },
})

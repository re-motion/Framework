// This file is part of the re-motion Core Framework (www.re-motion.org)
// Copyright (c) rubicon IT GmbH, www.rubicon.eu
// 
// The re-motion Core Framework is free software; you can redistribute it 
// and/or modify it under the terms of the GNU Lesser General Public License 
// as published by the Free Software Foundation; either version 2.1 of the 
// License, or (at your option) any later version.
// 
// re-motion is distributed in the hope that it will be useful, 
// but WITHOUT ANY WARRANTY; without even the implied warranty of 
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the 
// GNU Lesser General Public License for more details.
// 
// You should have received a copy of the GNU Lesser General Public License
// along with re-motion; if not, see http://www.gnu.org/licenses.
// 
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using log4net.Config;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Remotion.Logging.Log4Net;
using Remotion.Web.Development.WebTesting.BrowserLog;
using Remotion.Web.Development.WebTesting.Configuration;
using Remotion.Web.Development.WebTesting.IntegrationTests.Infrastructure;

[assembly: PerformBrowserLogCheck(true)]
[assembly: BrowserLogMinimumLevel(OpenQA.Selenium.LogLevel.Warning)]
[assembly: IgnoreBrowserLogMessage(ExpectedBrowserLogMessages.FavIconNotFound)]
[assembly: IgnoreBrowserLogMessage(ExpectedBrowserLogMessages.FontNotUsed)]
[assembly: IgnoreBrowserLogMessage(ExpectedBrowserLogMessages.BeforeUnloadAlertBlocked)]
[assembly: IgnoreBrowserLogMessage("https://assets.msn.com/.*")]
[assembly: IgnoreBrowserLogMessage("https://ntp.msn.com/.*")]
[assembly: IgnoreBrowserLogMessage("https://blogs.windows.com/.*")]

namespace Remotion.Web.Development.WebTesting.IntegrationTests
{  [SetUpFixture]
  public class SetUpFixture
  {
    private WebTestSetUpFixtureHelper _setUpFixtureHelper;

    [OneTimeSetUp]
    public void OneTimeSetUp ()
    {
      ProcessJob.AttachCurrentProcess();

      AppContext.SetSwitch("Switch.System.Net.DontEnableSchUseStrongCrypto", false);

      try
      {
        var loggerFactory = new LoggerFactory(new[] { new Log4NetLoggerProvider() });
        WebTestSettings.SetCurrent(WebTestSettings.CreateAppConfigBasedWebTestSettings(loggerFactory));

        _setUpFixtureHelper = WebTestSetUpFixtureHelper.CreateFromConfiguration<CustomWebTestConfigurationFactory>();
        var screenshotDirectory = _setUpFixtureHelper.ScreenshotDirectory;

        if (Directory.Exists(screenshotDirectory))
          Directory.Delete(screenshotDirectory, true);

        XmlConfigurator.Configure();
        _setUpFixtureHelper.OnSetUp();
      }
      catch (Exception e)
      {
        Console.WriteLine("SetUpFixture failed: " + e);
        Console.WriteLine();
        throw;
      }
    }

    [OneTimeTearDown]
    public void OneTimeTearDown ()
    {
      try
      {
        _setUpFixtureHelper.OnTearDown();
      }
      catch (Exception e)
      {
        Console.WriteLine("SetUpFixture failed: " + e);
        Console.WriteLine();
        throw;
      }
    }
  }
}

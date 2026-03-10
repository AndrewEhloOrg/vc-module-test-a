// Call this to register your module to main application
var moduleName = 'AndrewEhloOrg.TestA';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestAState', {
                    url: '/test-a',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'AndrewEhloOrg.TestA.helloWorldController',
                                template: 'Modules/$(AndrewEhloOrg.TestA)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-a',
                icon: 'fa fa-cube',
                title: 'TestA',
                priority: 100,
                action: function () { $state.go('workspace.TestAState'); },
                permission: 'test-a:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);

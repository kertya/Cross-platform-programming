Vagrant.configure("2") do |config|
  # Налаштування часу очікування та загальні параметри
  config.vm.boot_timeout = 600

  config.vm.define "ubuntu_node" do |node|
    node.vm.box = "ubuntu/focal64"
    
    # Прокидання портів: 8080 на Windows веде до 5186 в Ubuntu
    node.vm.network "forwarded_port", guest: 5186, host: 8080

    # Налаштування VirtualBox (GUI, пам'ять)
    node.vm.provider "virtualbox" do |vb|
      vb.gui = true
      vb.memory = "2048"
      vb.cpus = 2
    end

    node.vm.provision "shell", privileged: false, inline: <<-SHELL
      # 1. Налаштовуємо шляхи
      export DOTNET_ROOT=$HOME/.dotnet
      export PATH=$PATH:$HOME/.dotnet:$HOME/.dotnet/tools
      
      # 2. Видаляємо старий лог-файл, який належить root
      sudo rm -f $HOME/app.log

      echo "--- Перевірка встановлення ---"
      # Перевстановлюємо, якщо потрібно
      dotnet tool install -g EduTrack.Web.App --version 1.0.0 --add-source "http://192.168.56.1:5000/v3/index.json" --ignore-failed-sources || \
      dotnet tool update -g EduTrack.Web.App --version 1.0.0 --add-source "http://192.168.56.1:5000/v3/index.json" --ignore-failed-sources

      echo "--- Запуск сервісу ---"
      pkill -f edutrack || true
      
      # Використовуємо повний шлях до інструменту, щоб уникнути помилок з PATH
      # Увага: перевірте, чи назва файлу edutrack (маленькими) чи EduTrack (великими)
      # Ми спробуємо запустити через повний шлях до папки tools
      nohup $HOME/.dotnet/tools/edutrack --urls "http://0.0.0.0:5186" > $HOME/app.log 2>&1 &
      
      sleep 5
      echo "--- Результат запуску (app.log): ---"
      cat $HOME/app.log
    SHELL
  end
end